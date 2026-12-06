using ITAssetManager.Services.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        private readonly IAssetService assetService;
        private readonly IEmployeeService employeeService;

        public HomeController(IAssetService assetService, IEmployeeService employeeService)
        {
            this.assetService = assetService;
            this.employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveAssetsCount"] = await this.assetService.GetCountAsync(null, null);
            ViewData["EmployeesCount"] = await this.employeeService.GetCountAsync(null);

            return View();
        }
    }
}
