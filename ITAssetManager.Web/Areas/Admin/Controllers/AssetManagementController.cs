using AutoMapper;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.ViewModels.Admin.AssetManagement;
using ITAssetManager.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    using static ITAssetManager.GCommon.OutputMessages.Asset;
    using static ITAssetManager.GCommon.OutputMessages.Common;
    public class AssetManagementController : BaseAdminController
    {
        private readonly IAssetService assetService;
        private readonly IAssetCategoryService categoryService;
        private readonly IDepartmentService departmentService;
        private readonly IMapper mapper;
        private readonly ILogger<AssetManagementController> logger;

        public AssetManagementController(
            IAssetService assetService,
            IAssetCategoryService categoryService,
            IDepartmentService departmentService,
            IMapper mapper,
            ILogger<AssetManagementController> logger)
        {
            this.assetService = assetService;
            this.categoryService = categoryService;
            this.departmentService = departmentService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(AssetsManageIndexViewModel query)
        {
            int totalCount = await this.assetService.GetManagementCountAsync(query.SearchTerm);
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)DefaultPageSize));

            if (query.PageNumber > totalPages)
            {
                return RedirectToAction(nameof(Index), new { query.SearchTerm, PageNumber = totalPages });
            }

            IEnumerable<AssetAllDto> dtos = await this.assetService
                .GetAllForManagementAsync(query.SearchTerm, query.PageNumber);

            query.TotalCount = totalCount;
            query.Assets = this.mapper.Map<IEnumerable<AssetManageViewModel>>(dtos);
            query.Pagination = new PaginationViewModel
            {
                PageNumber = Math.Max(1, query.PageNumber),
                TotalPages = totalPages,
                RouteValues = string.IsNullOrWhiteSpace(query.SearchTerm)
                    ? new Dictionary<string, string>()
                    : new Dictionary<string, string> { [nameof(query.SearchTerm)] = query.SearchTerm },
            };

            return View(query);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new AssetFormViewModel();
            await this.LoadDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]  
        public async Task<IActionResult> Create(AssetFormViewModel model)
        {
            this.ValidatePurchaseDate(model);
            if (!ModelState.IsValid)
            {
                await this.LoadDropdownsAsync(model);
                return View(model);
            }

            try
            {
                int newId = await this.assetService.CreateAsync(this.mapper.Map<AssetFormDto>(model));

                TempData[SuccessMessageKey] = string.Format(CreatedMessage, model.Name);
                return RedirectToAction("Details", "Asset", new { area = "", id = newId });
            }
            catch (AssetManagerException ex)
            {
                return await this.ShowFormWithErrorAsync(model, ex);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                AssetFormDto dto = await this.assetService.GetForEditAsync(id);

                var model = this.mapper.Map<AssetFormViewModel>(dto);
                await this.LoadDropdownsAsync(model);

                return View(model);
            }
            catch (EntityNotFoundException ex)
            {
                this.logger.LogWarning(ex, ex.Message);
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, AssetFormViewModel model)
        {
            this.ValidatePurchaseDate(model);

            if (!ModelState.IsValid)
            {
                await this.LoadDropdownsAsync(model);
                return View(model);
            }

            try
            {
                await this.assetService.EditAsync(id, this.mapper.Map<AssetFormDto>(model));

                TempData[SuccessMessageKey] = string.Format(EditedMessage, model.Name);

                return RedirectToAction("Details", "Asset", new { area = "", id });
            }
            catch (AssetManagerException ex)
            {
                return await this.ShowFormWithErrorAsync(model, ex);
            }
        }

        [HttpPost]   
        public async Task<IActionResult> ToggleDelete(int id)
        {
            try
            {
                bool isDeletedNow = await this.assetService.ToggleDeleteAsync(id);

                TempData[SuccessMessageKey] = isDeletedNow ? DeletedMessage : RestoredMessage;
            }
            catch (EntityNotFoundException ex)
            {
                this.logger.LogWarning(ex, ex.Message);
                return NotFound();
            }
            catch (AssetManagerException ex)
            {
                TempData[ErrorMessageKey] = ex is BusinessRuleViolationException
                    ? ex.Message
                    : UnexpectedErrorMessage;
            }

            return RedirectToAction(nameof(Index));
        }
        private async Task LoadDropdownsAsync(AssetFormViewModel model)
        {
            model.Categories = await this.categoryService.GetAllForSelectAsync();
            model.Departments = await this.departmentService.GetAllForSelectAsync();
        }
        private void ValidatePurchaseDate(AssetFormViewModel model)
        {
            if (model.PurchaseDate.Date > DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.PurchaseDate), PurchaseDateInFutureMessage);
            }
        }
        private async Task<IActionResult> ShowFormWithErrorAsync(AssetFormViewModel model, AssetManagerException ex)
        {
            switch (ex)
            {
                case EntityAlreadyExistsException:
                    ModelState.AddModelError(nameof(model.SerialNumber), ex.Message);
                    break;

                case BusinessRuleViolationException:
                    ModelState.AddModelError(nameof(model.Status), ex.Message);
                    break;

                case EntityNotFoundException:
                    this.logger.LogWarning(ex, ex.Message);
                    ModelState.AddModelError(string.Empty, NotFoundMessage);
                    break;

                default:
                    this.logger.LogError(ex, ex.Message);
                    ModelState.AddModelError(string.Empty, UnexpectedErrorMessage);
                    break;
            }

            await this.LoadDropdownsAsync(model);
            return View(model);
        }
    }
}
