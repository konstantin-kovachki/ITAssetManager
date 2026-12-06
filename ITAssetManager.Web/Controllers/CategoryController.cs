using AutoMapper;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Categories;
using ITAssetManager.ViewModels.Categories;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly IAssetCategoryService categoryService;
        private readonly IMapper mapper;

        public CategoryController(IAssetCategoryService categoryService, IMapper mapper)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryListDto> categories = await this.categoryService.GetAllAsync();

            var model = this.mapper.Map<IEnumerable<CategoryIndexViewModel>>(categories);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                CategoryDetailsDto category = await this.categoryService.GetDetailsAsync(id);

                var model = this.mapper.Map<CategoryDetailsViewModel>(category);

                return View(model);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
