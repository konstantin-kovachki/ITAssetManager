using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using Moq;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class CategoryAndDepartmentServiceTests
    {
        private Mock<IAssetCategoryRepository> categoryRepository = null!;
        private Mock<IDepartmentRepository> departmentRepository = null!;
        private AssetCategoryService categoryService = null!;
        private DepartmentService departmentService = null!;

        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);

            this.categoryRepository = new Mock<IAssetCategoryRepository>();
            this.departmentRepository = new Mock<IDepartmentRepository>();

            this.categoryService = new AssetCategoryService(this.categoryRepository.Object, AutoMapperConfig.MapperInstance);
            this.departmentService = new DepartmentService(this.departmentRepository.Object, AutoMapperConfig.MapperInstance);
        }

        [Test]
        public async Task CategoryGetAllAsync_CountsTheAssetsOfEachCategory()
        {
            var laptops = new AssetCategory { Id = 1, Name = "Laptop" };
            laptops.Assets.Add(new Asset { Id = 1, Name = "Dell" });
            laptops.Assets.Add(new Asset { Id = 2, Name = "Lenovo" });

            this.categoryRepository
                .Setup(r => r.GetAllWithAssetsAsync())
                .ReturnsAsync(new List<AssetCategory> { laptops });
            var result = (await this.categoryService.GetAllAsync()).ToList();
            Assert.That(result[0].Name, Is.EqualTo("Laptop"));
            Assert.That(result[0].AssetsCount, Is.EqualTo(2));
        }

        [Test]
        public async Task CategoryGetDetailsAsync_ExistingId_ReturnsCategoryWithAssets()
        {
            var monitors = new AssetCategory { Id = 3, Name = "Monitor" };
            monitors.Assets.Add(new Asset { Id = 7, Name = "Dell UltraSharp" });

            this.categoryRepository
                .Setup(r => r.GetByIdWithAssetsAsync(3))
                .ReturnsAsync(monitors);
            var result = await this.categoryService.GetDetailsAsync(3);
            Assert.That(result.Name, Is.EqualTo("Monitor"));
            Assert.That(result.Assets.Count(), Is.EqualTo(1));
        }

        [Test]
        public void CategoryGetDetailsAsync_MissingId_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.categoryService.GetDetailsAsync(999));
        }

        [Test]
        public async Task DepartmentGetAllAsync_CountsAssetsAndEmployees()
        {
            var it = new Department { Id = 1, Name = "IT" };
            it.Assets.Add(new Asset { Id = 1, Name = "Dell" });
            it.Employees.Add(new Employee { Id = 1, FirstName = "Ivan", LastName = "Petrov" });
            it.Employees.Add(new Employee { Id = 2, FirstName = "Maria", LastName = "Ivanova" });

            this.departmentRepository
                .Setup(r => r.GetAllWithAssetsAndEmployeesAsync())
                .ReturnsAsync(new List<Department> { it });
            var result = (await this.departmentService.GetAllAsync()).ToList();
            Assert.That(result[0].AssetsCount, Is.EqualTo(1));
            Assert.That(result[0].EmployeesCount, Is.EqualTo(2));
        }

        [Test]
        public async Task DepartmentGetDetailsAsync_ExistingId_ReturnsEmployees()
        {
            var finance = new Department { Id = 2, Name = "Finance" };
            finance.Employees.Add(new Employee { Id = 2, FirstName = "Maria", LastName = "Georgieva" });

            this.departmentRepository
                .Setup(r => r.GetByIdWithAssetsAndEmployeesAsync(2))
                .ReturnsAsync(finance);
            var result = await this.departmentService.GetDetailsAsync(2);
            Assert.That(result.Name, Is.EqualTo("Finance"));
            Assert.That(result.Employees.First().FirstName, Is.EqualTo("Maria"));
        }

        [Test]
        public void DepartmentGetDetailsAsync_MissingId_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.departmentService.GetDetailsAsync(999));
        }
    }
}
