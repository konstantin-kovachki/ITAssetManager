using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Users;
using ITAssetManager.ViewModels.Admin.UserManagement;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web.Areas.Admin.Controllers
{
    public class UserManagementController : BaseAdminController
    {
        private readonly IUserService userService;
        private readonly IMapper mapper;

        public UserManagementController(IUserService userService, IMapper mapper)
        {
            this.userService = userService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<UserListDto> users = await this.userService.GetAllAsync();

            var model = this.mapper.Map<List<UserIndexViewModel>>(users);
            string? currentUserId = this.GetUserId();

            foreach (UserIndexViewModel user in model)
            {
                user.IsCurrentUser = user.Id == currentUserId;
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAdministrator(string id)
        {
            try
            {
                UserListDto user = await this.userService.ToggleAdministratorAsync(id, this.GetUserId()!);

                string message = user.IsAdministrator
                    ? OutputMessages.User.AdminGrantedMessage
                    : OutputMessages.User.AdminRemovedMessage;

                TempData[ApplicationConstants.SuccessMessageKey] = string.Format(message, user.Email);
            }
            catch (AssetManagerException ex)
            {
                TempData[ApplicationConstants.ErrorMessageKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                string email = await this.userService.DeleteAsync(id, this.GetUserId()!);

                TempData[ApplicationConstants.SuccessMessageKey] =
                    string.Format(OutputMessages.User.DeletedMessage, email);
            }
            catch (AssetManagerException ex)
            {
                TempData[ApplicationConstants.ErrorMessageKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
