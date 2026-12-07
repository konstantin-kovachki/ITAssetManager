using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class UserServiceTests
    {
        private const string AdminRole = ApplicationConstants.AdministratorRoleName;

        private Mock<UserManager<IdentityUser>> userManager = null!;
        private UserService userService = null!;

        [SetUp]
        public void SetUp()
        {
            var userStore = new Mock<IUserStore<IdentityUser>>();

            this.userManager = new Mock<UserManager<IdentityUser>>(
                userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            this.userService = new UserService(this.userManager.Object);
        }

        [Test]
        public async Task ToggleAdministratorAsync_NormalUser_BecomesAdministrator()
        {
            var user = new IdentityUser { Id = "user-2", Email = "user@test.com" };
            this.userManager.Setup(m => m.FindByIdAsync("user-2")).ReturnsAsync(user);
            this.userManager.Setup(m => m.IsInRoleAsync(user, AdminRole)).ReturnsAsync(false);
            this.userManager.Setup(m => m.AddToRoleAsync(user, AdminRole)).ReturnsAsync(IdentityResult.Success);
            var result = await this.userService.ToggleAdministratorAsync("user-2", "admin-1");
            Assert.That(result.IsAdministrator, Is.True);
            this.userManager.Verify(m => m.AddToRoleAsync(user, AdminRole), Times.Once);
        }

        [Test]
        public async Task ToggleAdministratorAsync_Administrator_LosesTheRole()
        {
            var user = new IdentityUser { Id = "user-3", Email = "other.admin@test.com" };
            this.userManager.Setup(m => m.FindByIdAsync("user-3")).ReturnsAsync(user);
            this.userManager.Setup(m => m.IsInRoleAsync(user, AdminRole)).ReturnsAsync(true);
            this.userManager.Setup(m => m.RemoveFromRoleAsync(user, AdminRole)).ReturnsAsync(IdentityResult.Success);
            var result = await this.userService.ToggleAdministratorAsync("user-3", "admin-1");
            Assert.That(result.IsAdministrator, Is.False);
        }

        [Test]
        public void ToggleAdministratorAsync_OwnAccount_ThrowsBusinessRuleViolationException()
        {
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.userService.ToggleAdministratorAsync("admin-1", "admin-1"));
        }

        [Test]
        public void ToggleAdministratorAsync_MissingUser_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.userService.ToggleAdministratorAsync("missing", "admin-1"));
        }

        [Test]
        public async Task DeleteAsync_OtherUser_DeletesAndReturnsEmail()
        {
            var user = new IdentityUser { Id = "user-4", Email = "old@test.com" };
            this.userManager.Setup(m => m.FindByIdAsync("user-4")).ReturnsAsync(user);
            this.userManager.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Success);
            string email = await this.userService.DeleteAsync("user-4", "admin-1");
            Assert.That(email, Is.EqualTo("old@test.com"));
            this.userManager.Verify(m => m.DeleteAsync(user), Times.Once);
        }

        [Test]
        public void DeleteAsync_OwnAccount_ThrowsBusinessRuleViolationException()
        {
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.userService.DeleteAsync("admin-1", "admin-1"));
        }

        [Test]
        public void DeleteAsync_IdentityFails_ThrowsEntityPersistFailureException()
        {
            var user = new IdentityUser { Id = "user-5", Email = "x@test.com" };
            this.userManager.Setup(m => m.FindByIdAsync("user-5")).ReturnsAsync(user);
            this.userManager.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Failed());
            Assert.ThrowsAsync<EntityPersistFailureException>(
                () => this.userService.DeleteAsync("user-5", "admin-1"));
        }
    }
}
