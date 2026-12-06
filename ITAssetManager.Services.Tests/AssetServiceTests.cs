using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using Moq;
using System.Linq.Expressions;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class AssetServiceTests
    {
        private Mock<IAssetRepository> repositoryMock = null!;
        private Mock<IAssetCategoryRepository> categoryRepositoryMock = null!;
        private Mock<IDepartmentRepository> departmentRepositoryMock = null!;
        private AssetService assetService = null!;
        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);
            IMapper mapper = AutoMapperConfig.MapperInstance;

            this.repositoryMock = new Mock<IAssetRepository>();
            this.categoryRepositoryMock = new Mock<IAssetCategoryRepository>();
            this.departmentRepositoryMock = new Mock<IDepartmentRepository>();
            this.categoryRepositoryMock.Setup(r => r.ExistsAsync(It.IsAny<int>())).ReturnsAsync(true);
            this.departmentRepositoryMock.Setup(r => r.ExistsAsync(It.IsAny<int>())).ReturnsAsync(true);
            this.repositoryMock.Setup(r => r.SerialNumberExistsAsync(It.IsAny<string>(), It.IsAny<int?>())).ReturnsAsync(false);
            this.repositoryMock.Setup(r => r.AddAsync(It.IsAny<Asset>())).ReturnsAsync(true);
            this.repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Asset>())).ReturnsAsync(true);

            this.assetService = new AssetService(
                this.repositoryMock.Object,
                this.categoryRepositoryMock.Object,
                this.departmentRepositoryMock.Object,
                mapper);
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllAssetsFromRepository()
        {
            this.FakeGetAllReturns(
                CreateAsset(1, "Dell Latitude"),
                CreateAsset(2, "HP EliteDesk"));
            var result = (await this.assetService.GetAllAsync(null, null)).ToList();
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].Name, Is.EqualTo("Dell Latitude"));
            Assert.That(result[1].Name, Is.EqualTo("HP EliteDesk"));
        }

        [Test]
        public async Task GetAllAsync_FillsCategoryAndDepartmentNames()
        {
            this.FakeGetAllReturns(CreateAsset(1, "Dell Latitude"));
            var result = (await this.assetService.GetAllAsync(null, null)).ToList();
            Assert.That(result[0].AssetCategoryName, Is.EqualTo("Laptop"));
            Assert.That(result[0].DepartmentName, Is.EqualTo("IT"));
        }

        [Test]
        public async Task GetAllAsync_WhenNoAssets_ReturnsEmptyList()
        {
            this.FakeGetAllReturns();
            var result = await this.assetService.GetAllAsync("dell", AssetStatus.InStorage);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetCountAsync_ReturnsCountFromRepository()
        {
            this.repositoryMock
                .Setup(r => r.CountAsync(It.IsAny<Expression<Func<Asset, bool>>?>(), It.IsAny<bool>()))
                .ReturnsAsync(14);
            int count = await this.assetService.GetCountAsync(null, null);

            
            Assert.That(count, Is.EqualTo(14));
        }

        [Test]
        public async Task GetDetailsAsync_ExistingId_ReturnsAssetDetails()
        {
            
            this.repositoryMock
                .Setup(r => r.GetDetailsByIdAsync(5))
                .ReturnsAsync(CreateAsset(5, "MacBook Air"));

            
            AssetDetailsDto result = await this.assetService.GetDetailsAsync(5);

           
            Assert.That(result.Id, Is.EqualTo(5));
            Assert.That(result.Name, Is.EqualTo("MacBook Air"));
            Assert.That(result.PurchasePrice, Is.EqualTo(100m));
        }

        [Test]
        public void GetDetailsAsync_MissingId_ThrowsEntityNotFoundException()
        {
            
            this.repositoryMock
                .Setup(r => r.GetDetailsByIdAsync(999))
                .ReturnsAsync((Asset?)null);

            
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.GetDetailsAsync(999));
        }

        

        [Test]
        public async Task CreateAsync_ValidForm_SavesAsset()
        {
           
            AssetFormDto form = CreateForm("NEW-001", AssetStatus.InStorage);

           
            await this.assetService.CreateAsync(form);

            
            this.repositoryMock.Verify(
                r => r.AddAsync(It.Is<Asset>(a => a.SerialNumber == "NEW-001")),
                Times.Once);
        }

        [Test]
        public void CreateAsync_SerialNumberTaken_ThrowsEntityAlreadyExistsException()
        {
            
            this.repositoryMock
                .Setup(r => r.SerialNumberExistsAsync("DUP-001", null))
                .ReturnsAsync(true);

           
            Assert.ThrowsAsync<EntityAlreadyExistsException>(
                () => this.assetService.CreateAsync(CreateForm("DUP-001", AssetStatus.InStorage)));
        }

        [Test]
        public void CreateAsync_StatusInUse_ThrowsBusinessRuleViolationException()
        {
            
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.CreateAsync(CreateForm("NEW-002", AssetStatus.InUse)));
        }

        [Test]
        public void CreateAsync_UnknownCategory_ThrowsEntityNotFoundException()
        {
            
            this.categoryRepositoryMock
                .Setup(r => r.ExistsAsync(It.IsAny<int>()))
                .ReturnsAsync(false);

            
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.CreateAsync(CreateForm("NEW-003", AssetStatus.InStorage)));
        }

        [Test]
        public void CreateAsync_SaveFails_ThrowsEntityPersistFailureException()
        {
          
            this.repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Asset>()))
                .ReturnsAsync(false);

            
            Assert.ThrowsAsync<EntityPersistFailureException>(
                () => this.assetService.CreateAsync(CreateForm("NEW-004", AssetStatus.InStorage)));
        }

        

        [Test]
        public async Task EditAsync_ValidForm_UpdatesTheLoadedAsset()
        {
            
            Asset asset = CreateAsset(7, "Old name");
            this.repositoryMock.Setup(r => r.GetByIdAsync(7, false)).ReturnsAsync(asset);

            AssetFormDto form = CreateForm("SN-7", AssetStatus.UnderRepair);
            form.Name = "New name";

            
            await this.assetService.EditAsync(7, form);

            
            Assert.That(asset.Name, Is.EqualTo("New name"));
            Assert.That(asset.Status, Is.EqualTo(AssetStatus.UnderRepair));
            this.repositoryMock.Verify(r => r.UpdateAsync(asset), Times.Once);
        }

        [Test]
        public void EditAsync_MissingAsset_ThrowsEntityNotFoundException()
        {
           
            this.repositoryMock.Setup(r => r.GetByIdAsync(999, false)).ReturnsAsync((Asset?)null);

            
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.assetService.EditAsync(999, CreateForm("X-1", AssetStatus.InStorage)));
        }

        [Test]
        public void EditAsync_AssignedAssetStatusChanged_ThrowsBusinessRuleViolationException()
        {
            
            Asset asset = CreateAsset(8, "Laptop");
            asset.Status = AssetStatus.InUse;
            this.repositoryMock.Setup(r => r.GetByIdAsync(8, false)).ReturnsAsync(asset);

           
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.EditAsync(8, CreateForm("SN-8", AssetStatus.InStorage)));
        }



        [Test]
        public async Task ToggleDeleteAsync_ActiveAsset_DeletesIt()
        {
            
            Asset asset = CreateAsset(9, "Monitor");
            this.repositoryMock.Setup(r => r.GetByIdAsync(9, true)).ReturnsAsync(asset);

            
            bool isDeletedNow = await this.assetService.ToggleDeleteAsync(9);

           
            Assert.That(isDeletedNow, Is.True);
            Assert.That(asset.IsDeleted, Is.True);
        }

        [Test]
        public async Task ToggleDeleteAsync_DeletedAsset_RestoresIt()
        {
            
            Asset asset = CreateAsset(10, "Monitor");
            asset.IsDeleted = true;
            this.repositoryMock.Setup(r => r.GetByIdAsync(10, true)).ReturnsAsync(asset);

          
            bool isDeletedNow = await this.assetService.ToggleDeleteAsync(10);

          
            Assert.That(isDeletedNow, Is.False);
            Assert.That(asset.IsDeleted, Is.False);
        }

        [Test]
        public void ToggleDeleteAsync_AssignedAsset_ThrowsBusinessRuleViolationException()
        {

            Asset asset = CreateAsset(11, "Phone");
            asset.Status = AssetStatus.InUse;
            this.repositoryMock.Setup(r => r.GetByIdAsync(11, true)).ReturnsAsync(asset);

            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.assetService.ToggleDeleteAsync(11));
        }


        private void FakeGetAllReturns(params Asset[] assets)
        {
            this.repositoryMock
                .Setup(r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Asset, bool>>?>(),
                    It.IsAny<int?>(),
                    It.IsAny<int?>(),
                    It.IsAny<bool>()))
                .ReturnsAsync(assets);
        }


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

        private static AssetFormDto CreateForm(string serialNumber, AssetStatus status)
        {
            return new AssetFormDto
            {
                Name = "Test asset",
                SerialNumber = serialNumber,
                PurchaseDate = new DateTime(2025, 1, 1),
                PurchasePrice = 500m,
                Status = status,
                AssetCategoryId = 1,
                DepartmentId = 1,
            };
        }
    }
}
