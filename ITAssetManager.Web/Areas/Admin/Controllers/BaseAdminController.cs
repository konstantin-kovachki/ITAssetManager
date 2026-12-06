using Microsoft.AspNetCore.Mvc;
using ITAssetManager.Web.Controllers;
using Microsoft.AspNetCore.Authorization;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    [Area(AdminAreaName)]
    [Authorize(Roles = AdministratorRoleName)]
    public class BaseAdminController : BaseController
    {
        
    }
}
