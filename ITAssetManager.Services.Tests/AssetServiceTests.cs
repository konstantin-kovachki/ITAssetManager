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
        private AssetService assetService = null!;

        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);
            IMapper mapper = AutoMapperConfig.MapperInstance;

            this.repositoryMock = new Mock<IAssetRepository>();
            this.assetService = new AssetService(this.repositoryMock.Object, mapper);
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
    }
}