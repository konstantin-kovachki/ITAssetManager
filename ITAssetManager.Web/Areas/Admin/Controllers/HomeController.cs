using ITAssetManager.Services.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        private readonly IAssetService assetService;

        public HomeController(IAssetService assetService)
        {
            this.assetService = assetService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveAssetsCount"] = await this.assetService.GetCountAsync(null, null);

            return View();
        }
    }
}
