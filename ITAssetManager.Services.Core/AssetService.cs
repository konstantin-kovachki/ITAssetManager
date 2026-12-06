using System.Linq.Expressions;
using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assets;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManager.Services.Core
{
    using static ITAssetManager.GCommon.ExceptionMessages;
    using static ITAssetManager.GCommon.OutputMessages.Asset;
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository assetRepository;
        private readonly IAssetCategoryRepository categoryRepository;
        private readonly IDepartmentRepository departmentRepository;
        private readonly IMapper mapper;

        public AssetService(
            IAssetRepository assetRepository,
            IAssetCategoryRepository categoryRepository,
            IDepartmentRepository departmentRepository,
            IMapper mapper)
        {
            this.assetRepository = assetRepository;
            this.categoryRepository = categoryRepository;
            this.departmentRepository = departmentRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<AssetAllDto>> GetAllAsync(
            string? searchTerm,
            AssetStatus? status,
            int pageNumber = 1,
            int pageSize = ApplicationConstants.DefaultPageSize)
        {
            IEnumerable<Asset> assets = await this.assetRepository.GetAllAsync(
                filter: BuildFilter(searchTerm, status),
                skip: CalculateSkip(pageNumber, pageSize),
                take: pageSize);

            return this.mapper.Map<IEnumerable<AssetAllDto>>(assets);
        }

        public async Task<int> GetCountAsync(string? searchTerm, AssetStatus? status)
        {
            return await this.assetRepository.CountAsync(BuildFilter(searchTerm, status));
        }

        public async Task<AssetDetailsDto> GetDetailsAsync(int id)
        {
            Asset? asset = await this.assetRepository.GetDetailsByIdAsync(id);

            if (asset == null)
            {
                throw new EntityNotFoundException(
                    string.Format(EntityNotFoundMessage, nameof(Asset), id));
            }

            return this.mapper.Map<AssetDetailsDto>(asset);
        }

        public async Task<IEnumerable<AssetAllDto>> GetAllForManagementAsync(
            string? searchTerm,
            int pageNumber = 1,
            int pageSize = ApplicationConstants.DefaultPageSize)
        {
            IEnumerable<Asset> assets = await this.assetRepository.GetAllAsync(
                filter: BuildFilter(searchTerm, null),
                skip: CalculateSkip(pageNumber, pageSize),
                take: pageSize,
                ignoreQueryFilters: true);   // admins see deleted assets too

            return this.mapper.Map<IEnumerable<AssetAllDto>>(assets);
        }

        public async Task<int> GetManagementCountAsync(string? searchTerm)
        {
            return await this.assetRepository.CountAsync(
                BuildFilter(searchTerm, null),
                ignoreQueryFilters: true);
        }

        public async Task<AssetFormDto> GetForEditAsync(int id)
        {
            Asset asset = await this.GetExistingAssetAsync(id);

            return this.mapper.Map<AssetFormDto>(asset);
        }

        public async Task<int> CreateAsync(AssetFormDto model)
        {
            if (model.Status == AssetStatus.InUse)
            {
                throw new BusinessRuleViolationException(InUseSetAutomaticallyMessage);
            }

            await this.ValidateFormAsync(model, editedAssetId: null);
            Asset asset = this.mapper.Map<Asset>(model);

            await this.SaveAsync(() => this.assetRepository.AddAsync(asset));

            return asset.Id;   // EF fills the Id after the INSERT
        }

        public async Task EditAsync(int id, AssetFormDto model)
        {
            Asset asset = await this.GetExistingAssetAsync(id);
            bool isAssigned = asset.Status == AssetStatus.InUse;

            if (isAssigned && model.Status != AssetStatus.InUse)
            {
                throw new BusinessRuleViolationException(AssignedAssetStatusLockedMessage);
            }

            if (!isAssigned && model.Status == AssetStatus.InUse)
            {
                throw new BusinessRuleViolationException(InUseSetAutomaticallyMessage);
            }

            await this.ValidateFormAsync(model, editedAssetId: id);
            this.mapper.Map(model, asset);

            await this.SaveAsync(() => this.assetRepository.UpdateAsync(asset));
        }

        public async Task<bool> ToggleDeleteAsync(int id)
        {
            Asset? asset = await this.assetRepository.GetByIdAsync(id, ignoreQueryFilters: true);

            if (asset == null)
            {
                throw new EntityNotFoundException(
                    string.Format(EntityNotFoundMessage, nameof(Asset), id));
            }

            if (!asset.IsDeleted && asset.Status == AssetStatus.InUse)
            {
                throw new BusinessRuleViolationException(AssignedAssetCannotBeDeletedMessage);
            }

            asset.IsDeleted = !asset.IsDeleted;   // true -> false, false -> true

            await this.SaveAsync(() => this.assetRepository.UpdateAsync(asset));

            return asset.IsDeleted;
        }
        private async Task<Asset> GetExistingAssetAsync(int id)
        {
            Asset? asset = await this.assetRepository.GetByIdAsync(id);

            if (asset == null)
            {
                throw new EntityNotFoundException(
                    string.Format(EntityNotFoundMessage, nameof(Asset), id));
            }

            return asset;
        }
        private async Task ValidateFormAsync(AssetFormDto model, int? editedAssetId)
        {
            if (await this.assetRepository.SerialNumberExistsAsync(model.SerialNumber, editedAssetId))
            {
                throw new EntityAlreadyExistsException(
                    string.Format(SerialNumberExistsMessage, model.SerialNumber));
            }
            if (!await this.categoryRepository.ExistsAsync(model.AssetCategoryId))
            {
                throw new EntityNotFoundException(
                    string.Format(EntityNotFoundMessage, nameof(AssetCategory), model.AssetCategoryId));
            }

            if (!await this.departmentRepository.ExistsAsync(model.DepartmentId))
            {
                throw new EntityNotFoundException(
                    string.Format(EntityNotFoundMessage, nameof(Department), model.DepartmentId));
            }
        }
        private async Task SaveAsync(Func<Task<bool>> saveOperation)
        {
            bool saved;

            try
            {
                saved = await saveOperation();
            }
            catch (DbUpdateException ex)
            {
                throw new EntityPersistFailureException(
                    string.Format(EntityPersistFailureMessage, nameof(Asset)), ex);
            }

            if (!saved)
            {
                throw new EntityPersistFailureException(
                    string.Format(EntityPersistFailureMessage, nameof(Asset)));
            }
        }
        private static int CalculateSkip(int pageNumber, int pageSize)
        {
            return (Math.Max(pageNumber, 1) - 1) * pageSize;
        }
        private static Expression<Func<Asset, bool>> BuildFilter(string? searchTerm, AssetStatus? status)
        {
            string term = searchTerm?.Trim() ?? string.Empty;
            bool hasTerm = term.Length > 0;
            bool hasStatus = status.HasValue;
            AssetStatus statusValue = status ?? default;
            return a =>
                (!hasTerm || a.Name.Contains(term) || a.SerialNumber.Contains(term)) &&
                (!hasStatus || a.Status == statusValue);
        }
    }
}
