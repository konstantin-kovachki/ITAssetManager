using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Employees;
using ITAssetManager.ViewModels.Admin.EmployeeManagement;
using ITAssetManager.ViewModels.Employees;
using ITAssetManager.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class EmployeeManagementController : BaseAdminController
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService;
        private readonly IMapper mapper;

        public EmployeeManagementController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IMapper mapper)
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(EmployeesManageIndexViewModel model)
        {
            int totalCount = await this.employeeService.GetCountAsync(model.SearchTerm);
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)ApplicationConstants.DefaultPageSize));

            IEnumerable<EmployeeAllDto> employees = await this.employeeService
                .GetAllAsync(model.SearchTerm, model.PageNumber);

            model.TotalCount = totalCount;
            model.Employees = this.mapper.Map<IEnumerable<EmployeeIndexViewModel>>(employees);
            model.Pagination = new PaginationViewModel
            {
                PageNumber = model.PageNumber,
                TotalPages = totalPages,
            };
            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                model.Pagination.RouteValues["SearchTerm"] = model.SearchTerm;
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeFormViewModel();
            await this.LoadDropdownsAsync(model, employeeId: null);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await this.LoadDropdownsAsync(model, employeeId: null);
                return View(model);
            }

            try
            {
                EmployeeFormDto dto = this.mapper.Map<EmployeeFormDto>(model);
                await this.employeeService.CreateAsync(dto);

                string fullName = $"{model.FirstName} {model.LastName}";
                TempData[ApplicationConstants.SuccessMessageKey] =
                    string.Format(OutputMessages.Employee.CreatedMessage, fullName);

                return RedirectToAction(nameof(Index));
            }
            catch (EntityAlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(model.Email), ex.Message);
            }
            catch (BusinessRuleViolationException ex)
            {
                ModelState.AddModelError(nameof(model.UserId), ex.Message);
            }
            catch (AssetManagerException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            await this.LoadDropdownsAsync(model, employeeId: null);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                EmployeeFormDto dto = await this.employeeService.GetForEditAsync(id);

                var model = this.mapper.Map<EmployeeFormViewModel>(dto);
                await this.LoadDropdownsAsync(model, employeeId: id);

                return View(model);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await this.LoadDropdownsAsync(model, employeeId: id);
                return View(model);
            }

            try
            {
                EmployeeFormDto dto = this.mapper.Map<EmployeeFormDto>(model);
                await this.employeeService.EditAsync(id, dto);

                string fullName = $"{model.FirstName} {model.LastName}";
                TempData[ApplicationConstants.SuccessMessageKey] =
                    string.Format(OutputMessages.Employee.EditedMessage, fullName);

                return RedirectToAction(nameof(Index));
            }
            catch (EntityAlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(model.Email), ex.Message);
            }
            catch (BusinessRuleViolationException ex)
            {
                ModelState.AddModelError(nameof(model.UserId), ex.Message);
            }
            catch (AssetManagerException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            await this.LoadDropdownsAsync(model, employeeId: id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleDelete(int id)
        {
            try
            {
                bool isDeletedNow = await this.employeeService.ToggleDeleteAsync(id);

                TempData[ApplicationConstants.SuccessMessageKey] = isDeletedNow
                    ? OutputMessages.Employee.DeletedMessage
                    : OutputMessages.Employee.RestoredMessage;
            }
            catch (AssetManagerException ex)
            {
                TempData[ApplicationConstants.ErrorMessageKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        private async Task LoadDropdownsAsync(EmployeeFormViewModel model, int? employeeId)
        {
            model.Departments = await this.departmentService.GetAllForSelectAsync();
            model.Users = await this.employeeService.GetFreeUsersAsync(employeeId);
        }
    }
}
