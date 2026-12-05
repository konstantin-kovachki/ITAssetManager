using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using Moq;

namespace ITAssetManager.Services.Tests
{
    // We test the REAL AssetService, but give it FAKE repositories (made with Moq),
    // so no database is needed. Each test decides what the "database" returns.
    //
    // Every test has 3 parts:  Arrange (prepare) – Act (call) – Assert (check).
    [TestFixture]
    public class AssetServiceTests
    {
        private Mock<IAssetRepository> assetRepository = null!;
        private Mock<IAssetCategoryRepository> categoryRepository = null!;
        private Mock<IDepartmentRepository> departmentRepository = null!;
        private AssetService assetService = null!;

        // Runs before EVERY test, so each test starts clean.
        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);

            this.assetRepository = new Mock<IAssetRepository>();
            this.categoryRepository = new Mock<IAssetCategoryRepository>();
            this.departmentRepository = new Mock<IDepartmentRepository>();

            // Default answers ("everything is fine"). A test changes one when it needs to.
            this.categoryRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            this.departmentRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            this.assetRepository.Setup(r => r.AddAsync(It.IsAny<Asset>())).ReturnsAsync(true);
            this.assetRepository.Setup(r => r.UpdateAsync(It.IsAny<Asset>())).ReturnsAsync(true);

            this.assetService = new AssetService(
                this.assetRepository.Object,
                this.categoryRepository.Object,
                this.departmentRepository.Object,
                AutoMapperConfig.MapperInstance);
        }

        // ---------- GetAllAsync ----------

        [Test]
        public async Task GetAllAsync_ReturnsAssetsWithCategoryAndDepartmentNames()
        {
            // Arrange – page 1: skip 0, take 6
            this.assetRepository
                .Setup(r => r.GetAllAsync(null, null, 0, 6, false))
                .ReturnsAsync(new List<Asset> { CreateAsset(1, "Dell Latitude") });

            // Act
            var result = (await this.assetService.GetAllAsync(null, null, 1)).ToList();

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Dell Latitude"));
            Assert.That(result[0].AssetCategoryName, Is.EqualTo("Laptop"));
            Assert.That(result[0].DepartmentName, Is.EqualTo("IT"));
        }

        [Test]
        public async Task GetAllAsync_PageTwo_SkipsTheFirstSixAssets()
        {
            // Arrange – page 2 must ask the repository for skip 6, take 6
            this.assetRepository
                .Setup(r => r.GetAllAsync(null, null, 6, 6, false))
                .ReturnsAsync(new List<Asset> { CreateAsset(7, "Seventh asset") });

            // Act
            var result = (await this.assetService.GetAllAsync(null, null, 2)).ToList();

            // Assert
            Assert.That(result[0].Name, Is.EqualTo("Seventh asset"));
        }

        [Test]
        public async Task GetCountAsync_ReturnsCountFromRepository()
        {
            // Arrange
            this.assetRepository
                .Setup(r => r.CountAsync("dell", null, false))
                .ReturnsAsync(3);

            // Act
            int count = await this.assetService.GetCountAsync("dell", null);

            // Assert
            Assert.That(count, Is.EqualTo(3));
        }

        // ---------- GetDetailsAsync ----------

        [Test]
        public async Task GetDetailsAsync_ExistingId_ReturnsDetails()
        {
            // Arrange
            this.assetRepository
                .Setup(r => r.GetDetailsByIdAsync(5))
                .ReturnsAsync(CreateAsset(5, "MacBook Air"));

            // Act
            AssetDetailsDto result = await this.assetService.GetDetailsAsync(5);

            // Assert
            Assert.That(result.Name, Is.EqualTo("MacBook Air"));
            Assert.That(result.PurchasePrice, Is.EqualTo(100m));
        }

        [Test]
        public void GetDetailsAsync_MissingId_ThrowsEntityNotFoundException()
        {
            // Arrange – nothing set up for id 999, so Moq returns null

            // Act + Assert
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.GetDetailsAsync(999));
        }

        // ---------- CreateAsync ----------

        [Test]
        public async Task CreateAsync_ValidForm_AddsTheAsset()
        {
            // Act
            await this.assetService.CreateAsync(CreateForm(AssetStatus.InStorage));

            // Assert – AddAsync was called exactly once
            this.assetRepository.Verify(r => r.AddAsync(It.IsAny<Asset>()), Times.Once);
        }

        [Test]
        public void CreateAsync_SerialNumberTaken_ThrowsEntityAlreadyExistsException()
        {
            // Arrange – the serial number is already used
            this.assetRepository
                .Setup(r => r.SerialNumberExistsAsync("NEW-001", null))
                .ReturnsAsync(true);

            // Act + Assert
            Assert.ThrowsAsync<EntityAlreadyExistsException>(
                () => this.assetService.CreateAsync(CreateForm(AssetStatus.InStorage)));
        }

        [Test]
        public void CreateAsync_StatusInUse_ThrowsBusinessRuleViolationException()
        {
            // Act + Assert – a new asset can't start as "In use"
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.CreateAsync(CreateForm(AssetStatus.InUse)));
        }

        [Test]
        public void CreateAsync_UnknownCategory_ThrowsEntityNotFoundException()
        {
            // Arrange – the form sends a category that doesn't exist
            AssetFormDto form = CreateForm(AssetStatus.InStorage);
            form.AssetCategoryId = 999;

            // Act + Assert
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.CreateAsync(form));
        }

        [Test]
        public void CreateAsync_SaveFails_ThrowsEntityPersistFailureException()
        {
            // Arrange – the database saved nothing
            this.assetRepository
                .Setup(r => r.AddAsync(It.IsAny<Asset>()))
                .ReturnsAsync(false);

            // Act + Assert
            Assert.ThrowsAsync<EntityPersistFailureException>(
                () => this.assetService.CreateAsync(CreateForm(AssetStatus.InStorage)));
        }

        // ---------- EditAsync ----------

        [Test]
        public async Task EditAsync_ValidForm_ChangesTheAsset()
        {
            // Arrange
            Asset asset = CreateAsset(7, "Old name");
            this.assetRepository.Setup(r => r.GetByIdAsync(7, false)).ReturnsAsync(asset);

            AssetFormDto form = CreateForm(AssetStatus.UnderRepair);
            form.Name = "New name";

            // Act
            await this.assetService.EditAsync(7, form);

            // Assert
            Assert.That(asset.Name, Is.EqualTo("New name"));
            Assert.That(asset.Status, Is.EqualTo(AssetStatus.UnderRepair));
        }

        [Test]
        public void EditAsync_MissingAsset_ThrowsEntityNotFoundException()
        {
            // Act + Assert – nothing set up for id 999
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.EditAsync(999, CreateForm(AssetStatus.InStorage)));
        }

        [Test]
        public void EditAsync_ChangingStatusOfAssetInUse_ThrowsBusinessRuleViolationException()
        {
            // Arrange – the asset is assigned to someone
            Asset asset = CreateAsset(8, "Laptop");
            asset.Status = AssetStatus.InUse;
            this.assetRepository.Setup(r => r.GetByIdAsync(8, false)).ReturnsAsync(asset);

            // Act + Assert – the form tries to change it to "In storage"
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.EditAsync(8, CreateForm(AssetStatus.InStorage)));
        }

        // ---------- ToggleDeleteAsync ----------

        [Test]
        public async Task ToggleDeleteAsync_ActiveAsset_DeletesIt()
        {
            // Arrange
            Asset asset = CreateAsset(9, "Monitor");
            this.assetRepository.Setup(r => r.GetByIdAsync(9, true)).ReturnsAsync(asset);

            // Act
            bool isDeleted = await this.assetService.ToggleDeleteAsync(9);

            // Assert
            Assert.That(isDeleted, Is.True);
        }

        [Test]
        public async Task ToggleDeleteAsync_DeletedAsset_RestoresIt()
        {
            // Arrange
            Asset asset = CreateAsset(10, "Monitor");
            asset.IsDeleted = true;
            this.assetRepository.Setup(r => r.GetByIdAsync(10, true)).ReturnsAsync(asset);

            // Act
            bool isDeleted = await this.assetService.ToggleDeleteAsync(10);

            // Assert
            Assert.That(isDeleted, Is.False);
        }

        [Test]
        public void ToggleDeleteAsync_AssetInUse_ThrowsBusinessRuleViolationException()
        {
            // Arrange
            Asset asset = CreateAsset(11, "Phone");
            asset.Status = AssetStatus.InUse;
            this.assetRepository.Setup(r => r.GetByIdAsync(11, true)).ReturnsAsync(asset);

            // Act + Assert
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.ToggleDeleteAsync(11));
        }

        // ---------- Test data helpers ----------

        private static Asset CreateAsset(int id, string name)
        {
            return new Asset
            {
                Id = id,
                Name = name,
                SerialNumber = "SN-" + id,
                Status = AssetStatus.InStorage,
                PurchaseDate = new DateTime(2025, 1, 1),
                PurchasePrice = 100m,
                AssetCategory = new AssetCategory { Id = 1, Name = "Laptop" },
                Department = new Department { Id = 1, Name = "IT" },
            };
        }

        private static AssetFormDto CreateForm(AssetStatus status)
        {
            return new AssetFormDto
            {
                Name = "Test asset",
                SerialNumber = "NEW-001",
                PurchaseDate = new DateTime(2025, 1, 1),
                PurchasePrice = 500m,
                Status = status,
                AssetCategoryId = 1,
                DepartmentId = 1,
            };
        }
    }
}
