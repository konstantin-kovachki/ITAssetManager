using ITAssetManager.Services.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        private readonly IAssetService assetService;
        private readonly IEmployeeService employeeService;
        private readonly IAssignmentService assignmentService;

        public HomeController(IAssetService assetService, 
            IEmployeeService employeeService,
            IAssignmentService assignmentService)
        {
            this.assetService = assetService;
            this.employeeService = employeeService;
            this.assignmentService = assignmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveAssetsCount"] = await this.assetService.GetCountAsync(null, null);
            ViewData["EmployeesCount"] = await this.employeeService.GetCountAsync(null);
            ViewData["ActiveAssignmentsCount"] = await this.assignmentService.GetCountAsync(activeOnly: true);


            return View();
        }
    }
}
