using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core
{
    using static ITAssetManager.GCommon.ExceptionMessages;
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository assetRepository;
        private readonly IMapper mapper;

        public AssetService(IAssetRepository assetRepository, IMapper mapper)
        {
            this.assetRepository = assetRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<AssetAllDto>> GetAllAsync(
       string? searchTerm,
       AssetStatus? status,
       int pageNumber = 1,
       int pageSize = ApplicationConstants.DefaultPageSize)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int skip = (pageNumber - 1) * pageSize;

            IEnumerable<Asset> assets = await this.assetRepository.GetAllAsync(
                filter: BuildFilter(searchTerm, status),
                skip: skip,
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
