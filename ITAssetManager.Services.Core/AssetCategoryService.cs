using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Categories;
using ITAssetManager.Services.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core
{
    public class AssetCategoryService : IAssetCategoryService
    {
        private readonly IAssetCategoryRepository categoryRepository;
        private readonly IMapper mapper;

        public AssetCategoryService(IAssetCategoryRepository categoryRepository, IMapper mapper)
        {
            this.categoryRepository = categoryRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<CategoryListDto>> GetAllAsync()
        {
            var categories = await this.categoryRepository.GetAllWithAssetsAsync();

            return this.mapper.Map<IEnumerable<CategoryListDto>>(categories);
        }

        public async Task<IEnumerable<LookupDto>> GetAllForSelectAsync()
        {
            var categories = await this.categoryRepository.GetAllAsync();

            return this.mapper.Map<IEnumerable<LookupDto>>(categories);
        }

        public async Task<CategoryDetailsDto> GetDetailsAsync(int id)
        {
            AssetCategory? category = await this.categoryRepository.GetByIdWithAssetsAsync(id);

            if (category == null)
            {
                throw new EntityNotFoundException(OutputMessages.Category.NotFoundMessage);
            }

            return this.mapper.Map<CategoryDetailsDto>(category);
        }
    }
}
