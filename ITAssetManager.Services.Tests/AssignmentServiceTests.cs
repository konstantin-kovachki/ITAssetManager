using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.Services.Models.Assignments;
using Moq;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class AssignmentServiceTests
    {
        private Mock<IAssetAssignmentRepository> assignmentRepository = null!;
        private Mock<IAssetRepository> assetRepository = null!;
        private Mock<IEmployeeRepository> employeeRepository = null!;
        private AssignmentService assignmentService = null!;

        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);

            this.assignmentRepository = new Mock<IAssetAssignmentRepository>();
            this.assetRepository = new Mock<IAssetRepository>();
            this.employeeRepository = new Mock<IEmployeeRepository>();
            this.assignmentRepository.Setup(r => r.AddAsync(It.IsAny<AssetAssignment>())).ReturnsAsync(true);
            this.assignmentRepository.Setup(r => r.UpdateAsync(It.IsAny<AssetAssignment>())).ReturnsAsync(true);

            this.assignmentService = new AssignmentService(
                this.assignmentRepository.Object,
                this.assetRepository.Object,
                this.employeeRepository.Object,
                AutoMapperConfig.MapperInstance);
        }

        [Test]
        public async Task AssignAsync_FreeAsset_SetsStatusInUseAndSaves()
        {
            var asset = new Asset { Id = 1, Name = "Dell", Status = AssetStatus.InStorage };
            this.assetRepository.Setup(r => r.GetByIdAsync(1, false)).ReturnsAsync(asset);
            this.employeeRepository.Setup(r => r.GetByIdAsync(2, false)).ReturnsAsync(new Employee { Id = 2 });
            await this.assignmentService.AssignAsync(new AssignmentFormDto { AssetId = 1, EmployeeId = 2 });
            Assert.That(asset.Status, Is.EqualTo(AssetStatus.InUse));
            this.assignmentRepository.Verify(r => r.AddAsync(It.IsAny<AssetAssignment>()), Times.Once);
        }

        [Test]
        public void AssignAsync_AssetAlreadyInUse_ThrowsBusinessRuleViolationException()
        {
            var asset = new Asset { Id = 1, Name = "Dell", Status = AssetStatus.InUse };
            this.assetRepository.Setup(r => r.GetByIdAsync(1, false)).ReturnsAsync(asset);
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assignmentService.AssignAsync(new AssignmentFormDto { AssetId = 1, EmployeeId = 2 }));
        }

        [Test]
        public void AssignAsync_MissingEmployee_ThrowsEntityNotFoundException()
        {
            var asset = new Asset { Id = 1, Name = "Dell", Status = AssetStatus.InStorage };
            this.assetRepository.Setup(r => r.GetByIdAsync(1, false)).ReturnsAsync(asset);
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assignmentService.AssignAsync(new AssignmentFormDto { AssetId = 1, EmployeeId = 999 }));
        }

        [Test]
        public async Task ReturnAsync_ActiveAssignment_PutsAssetBackInStorage()
        {
            var assignment = new AssetAssignment
            {
                Id = 10,
                Asset = new Asset { Id = 1, Status = AssetStatus.InUse },
                ReturnedOn = null,
            };
            this.assignmentRepository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(assignment);
            await this.assignmentService.ReturnAsync(10);
            Assert.That(assignment.ReturnedOn, Is.Not.Null);
            Assert.That(assignment.Asset.Status, Is.EqualTo(AssetStatus.InStorage));
        }

        [Test]
        public void ReturnAsync_AlreadyReturned_ThrowsBusinessRuleViolationException()
        {
            var assignment = new AssetAssignment
            {
                Id = 11,
                Asset = new Asset { Id = 1, Status = AssetStatus.InStorage },
                ReturnedOn = new DateTime(2025, 5, 1),
            };
            this.assignmentRepository.Setup(r => r.GetByIdAsync(11)).ReturnsAsync(assignment);
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assignmentService.ReturnAsync(11));
        }

        [Test]
        public void ReturnAsync_MissingAssignment_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assignmentService.ReturnAsync(999));
        }

        [Test]
        public async Task GetAvailableAssetsAsync_ShowsNameAndSerialNumber()
        {
            this.assignmentRepository
                .Setup(r => r.GetAvailableAssetsAsync())
                .ReturnsAsync(new List<Asset> { new Asset { Id = 1, Name = "Dell", SerialNumber = "DL-1" } });
            var result = (await this.assignmentService.GetAvailableAssetsAsync()).ToList();
            Assert.That(result[0].Name, Is.EqualTo("Dell (DL-1)"));
        }

        [Test]
        public async Task GetEmployeesAsync_ShowsFullName()
        {
            this.assignmentRepository
                .Setup(r => r.GetEmployeesAsync())
                .ReturnsAsync(new List<Employee> { new Employee { Id = 1, FirstName = "Ivan", LastName = "Petrov" } });
            var result = (await this.assignmentService.GetEmployeesAsync()).ToList();
            Assert.That(result[0].Name, Is.EqualTo("Ivan Petrov"));
        }

        [Test]
        public async Task GetEmployeeNameByUserIdAsync_NotLinked_ReturnsNull()
        {
            string? name = await this.assignmentService.GetEmployeeNameByUserIdAsync("user-1");
            Assert.That(name, Is.Null);
        }

        [Test]
        public async Task GetByUserIdAsync_ReturnsAssignmentsWithAssetNames()
        {
            var assignment = new AssetAssignment
            {
                Id = 1,
                Asset = new Asset { Name = "Dell", SerialNumber = "DL-1" },
                Employee = new Employee { FirstName = "Ivan", LastName = "Petrov" },
                AssignedOn = new DateTime(2025, 1, 1),
            };
            this.assignmentRepository
                .Setup(r => r.GetByUserIdAsync("user-1"))
                .ReturnsAsync(new List<AssetAssignment> { assignment });
            var result = (await this.assignmentService.GetByUserIdAsync("user-1")).ToList();
            Assert.That(result[0].AssetName, Is.EqualTo("Dell"));
            Assert.That(result[0].EmployeeFirstName, Is.EqualTo("Ivan"));
        }
    }
}
