using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.Services.Models.Common;
using Moq;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class LookupServicesTests
    {
        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);
        }

        [Test]
        public async Task AssetCategoryService_GetAllForSelectAsync_ReturnsIdAndName()
        {
            var repositoryMock = new Mock<IAssetCategoryRepository>();
            repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new[]
                {
                    new AssetCategory { Id = 1, Name = "Laptop" },
                    new AssetCategory { Id = 3, Name = "Monitor" },
                });

            var service = new AssetCategoryService(repositoryMock.Object, AutoMapperConfig.MapperInstance);
            List<LookupDto> result = (await service.GetAllForSelectAsync()).ToList();
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[1].Id, Is.EqualTo(3));
            Assert.That(result[1].Name, Is.EqualTo("Monitor"));
        }

        [Test]
        public async Task DepartmentService_GetAllForSelectAsync_ReturnsIdAndName()
        {
            var repositoryMock = new Mock<IDepartmentRepository>();
            repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new[] { new Department { Id = 2, Name = "Finance" } });

            var service = new DepartmentService(repositoryMock.Object, AutoMapperConfig.MapperInstance);
            List<LookupDto> result = (await service.GetAllForSelectAsync()).ToList();
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Id, Is.EqualTo(2));
            Assert.That(result[0].Name, Is.EqualTo("Finance"));
        }
    }
}
