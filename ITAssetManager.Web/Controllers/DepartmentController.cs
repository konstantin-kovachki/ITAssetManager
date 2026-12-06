using AutoMapper;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Departments;
using ITAssetManager.ViewModels.Departments;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Controllers
{
    public class DepartmentController : BaseController
    {
        private readonly IDepartmentService departmentService;
        private readonly IMapper mapper;

        public DepartmentController(IDepartmentService departmentService, IMapper mapper)
        {
            this.departmentService = departmentService;
            this.mapper = mapper;
        }

        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<DepartmentListDto> departments = await this.departmentService.GetAllAsync();

            var model = this.mapper.Map<IEnumerable<DepartmentIndexViewModel>>(departments);

            return View(model);
        }

       
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                DepartmentDetailsDto department = await this.departmentService.GetDetailsAsync(id);

                var model = this.mapper.Map<DepartmentDetailsViewModel>(department);

                return View(model);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
