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

    // Business logic for assets. It decides WHAT to load and WHAT is allowed,
    // turns entities into DTOs, and never touches the DbContext directly.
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

        // =====================================================================
        // Catalog (Step 5)
        // =====================================================================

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

        // =====================================================================
        // Management (Step 6)
        // =====================================================================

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
            // A NEW asset can't start as "In use" – nobody has it yet.
            if (model.Status == AssetStatus.InUse)
            {
                throw new BusinessRuleViolationException(InUseSetAutomaticallyMessage);
            }

            await this.ValidateFormAsync(model, editedAssetId: null);

            // AssetFormDto -> new Asset (map from IMapTo<Asset>)
            Asset asset = this.mapper.Map<Asset>(model);

            await this.SaveAsync(() => this.assetRepository.AddAsync(asset));

            return asset.Id;   // EF fills the Id after the INSERT
        }

        public async Task EditAsync(int id, AssetFormDto model)
        {
            Asset asset = await this.GetExistingAssetAsync(id);

            // "In use" belongs to assignments (Step 9), not to this form:
            //  - an assigned asset keeps "In use" until it is returned;
            //  - a free asset can't be switched to "In use" by hand.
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

            // Copy the form values ONTO the loaded entity (not into a new object),
            // so EF updates the existing row. Id and IsDeleted stay untouched.
            this.mapper.Map(model, asset);

            await this.SaveAsync(() => this.assetRepository.UpdateAsync(asset));
        }

        public async Task<bool> ToggleDeleteAsync(int id)
        {
            // ignoreQueryFilters: true -> also finds deleted assets, so we can restore them.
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

        // =====================================================================
        // Private helpers
        // =====================================================================

        // Loads an active (not deleted) asset for editing, or throws.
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

        // Rules that need the DATABASE (attributes on the form can't check them).
        private async Task ValidateFormAsync(AssetFormDto model, int? editedAssetId)
        {
            // Unique serial number (the asset being edited may keep its own).
            if (await this.assetRepository.SerialNumberExistsAsync(model.SerialNumber, editedAssetId))
            {
                throw new EntityAlreadyExistsException(
                    string.Format(SerialNumberExistsMessage, model.SerialNumber));
            }

            // Parameter tampering protection: the dropdowns only offer real Ids,
            // but anyone can edit the HTML and send AssetCategoryId=9999.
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

        // Runs a repository save and turns any failure into our own exception.
        // Func<Task<bool>> = "a method with no parameters that returns Task<bool>",
        // e.g. () => this.assetRepository.AddAsync(asset)
        private async Task SaveAsync(Func<Task<bool>> saveOperation)
        {
            bool saved;

            try
            {
                saved = await saveOperation();
            }
            catch (DbUpdateException ex)
            {
                // Includes DbUpdateConcurrencyException (someone changed the row meanwhile).
                // The original exception is kept as innerException for the log.
                throw new EntityPersistFailureException(
                    string.Format(EntityPersistFailureMessage, nameof(Asset)), ex);
            }

            if (!saved)
            {
                throw new EntityPersistFailureException(
                    string.Format(EntityPersistFailureMessage, nameof(Asset)));
            }
        }

        // Page 1 -> skip 0, page 2 -> skip 6, ... (page numbers below 1 count as page 1)
        private static int CalculateSkip(int pageNumber, int pageSize)
        {
            return (Math.Max(pageNumber, 1) - 1) * pageSize;
        }

        // Builds ONE condition (WHERE ...) from the optional search text and status.
        // It returns an Expression (not a Func), so EF can translate it to SQL.
        private static Expression<Func<Asset, bool>> BuildFilter(string? searchTerm, AssetStatus? status)
        {
            string term = searchTerm?.Trim() ?? string.Empty;
            bool hasTerm = term.Length > 0;

            // Copy the nullable status into plain variables: reading status.Value
            // when status is null would throw while EF prepares the SQL parameters.
            bool hasStatus = status.HasValue;
            AssetStatus statusValue = status ?? default;

            // A part that wasn't given becomes (true || ...) and lets every asset through.
            return a =>
                (!hasTerm || a.Name.Contains(term) || a.SerialNumber.Contains(term)) &&
                (!hasStatus || a.Status == statusValue);
        }

        public Task<IEnumerable<AssetAllDto>> GetAllAsync(string? searchTerm, AssetStatus? status, int pageNumber, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetCountAsync(string? searchTerm, AssetStatus? status, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }
    }
}
