using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assignments;
using ITAssetManager.ViewModels.Admin.AssignmentManagement;
using ITAssetManager.ViewModels.Assignments;
using ITAssetManager.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class AssignmentManagementController : BaseAdminController
    {
        private readonly IAssignmentService assignmentService;
        private readonly IMapper mapper;

        public AssignmentManagementController(IAssignmentService assignmentService, IMapper mapper)
        {
            this.assignmentService = assignmentService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(AssignmentsManageIndexViewModel model)
        {
            int totalCount = await this.assignmentService.GetCountAsync(model.ActiveOnly);
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)ApplicationConstants.DefaultPageSize));

            IEnumerable<AssignmentAllDto> assignments = await this.assignmentService
                .GetAllAsync(model.ActiveOnly, model.PageNumber);

            model.TotalCount = totalCount;
            model.Assignments = this.mapper.Map<IEnumerable<AssignmentIndexViewModel>>(assignments);
            model.Pagination = new PaginationViewModel
            {
                PageNumber = model.PageNumber,
                TotalPages = totalPages,
            };
            if (model.ActiveOnly)
            {
                model.Pagination.RouteValues["ActiveOnly"] = "true";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new AssignmentFormViewModel();
            await this.LoadDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AssignmentFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await this.LoadDropdownsAsync(model);
                return View(model);
            }

            try
            {
                AssignmentFormDto dto = this.mapper.Map<AssignmentFormDto>(model);
                await this.assignmentService.AssignAsync(dto);

                TempData[ApplicationConstants.SuccessMessageKey] = OutputMessages.Assignment.AssignedMessage;

                return RedirectToAction(nameof(Index), new { ActiveOnly = true });
            }
            catch (BusinessRuleViolationException ex)
            {
                ModelState.AddModelError(nameof(model.AssetId), ex.Message);
            }
            catch (EntityNotFoundException ex)
            {
                ModelState.AddModelError(nameof(model.EmployeeId), ex.Message);
            }
            catch (AssetManagerException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            await this.LoadDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Return(int id)
        {
            try
            {
                await this.assignmentService.ReturnAsync(id);

                TempData[ApplicationConstants.SuccessMessageKey] = OutputMessages.Assignment.ReturnedMessage;
            }
            catch (AssetManagerException ex)
            {
                TempData[ApplicationConstants.ErrorMessageKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownsAsync(AssignmentFormViewModel model)
        {
            model.Assets = await this.assignmentService.GetAvailableAssetsAsync();
            model.Employees = await this.assignmentService.GetEmployeesAsync();
        }
    }
}
