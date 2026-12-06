using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.Services.Models.Employees;
using Moq;

namespace ITAssetManager.Services.Tests
{
    [TestFixture]
    public class EmployeeServiceTests
    {
        private Mock<IEmployeeRepository> employeeRepository = null!;
        private Mock<IDepartmentRepository> departmentRepository = null!;
        private EmployeeService employeeService = null!;

        [SetUp]
        public void SetUp()
        {
            AutoMapperConfig.RegisterMappings(typeof(AssetAllDto).Assembly);

            this.employeeRepository = new Mock<IEmployeeRepository>();
            this.departmentRepository = new Mock<IDepartmentRepository>();
            this.departmentRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
            this.employeeRepository.Setup(r => r.AddAsync(It.IsAny<Employee>())).ReturnsAsync(true);
            this.employeeRepository.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);

            this.employeeService = new EmployeeService(
                this.employeeRepository.Object,
                this.departmentRepository.Object,
                AutoMapperConfig.MapperInstance);
        }

        [Test]
        public async Task GetAllAsync_ReturnsEmployeesWithDepartmentName()
        {
            var employee = CreateEmployee(1);
            employee.Department = new Department { Id = 1, Name = "IT" };

            this.employeeRepository
                .Setup(r => r.GetAllAsync(null, 0, 6))
                .ReturnsAsync(new List<Employee> { employee });
            var result = (await this.employeeService.GetAllAsync(null, 1)).ToList();
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].DepartmentName, Is.EqualTo("IT"));
        }

        [Test]
        public async Task GetCountAsync_ReturnsCountFromRepository()
        {
            this.employeeRepository.Setup(r => r.CountAsync("ivan")).ReturnsAsync(2);
            int count = await this.employeeService.GetCountAsync("ivan");
            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public async Task CreateAsync_ValidForm_AddsTheEmployee()
        {
            await this.employeeService.CreateAsync(CreateForm());
            this.employeeRepository.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Once);
        }

        [Test]
        public void CreateAsync_EmailTaken_ThrowsEntityAlreadyExistsException()
        {
            this.employeeRepository
                .Setup(r => r.EmailExistsAsync("new.person@company.com", null))
                .ReturnsAsync(true);
            Assert.ThrowsAsync<EntityAlreadyExistsException>(
                () => this.employeeService.CreateAsync(CreateForm()));
        }

        [Test]
        public void CreateAsync_UnknownDepartment_ThrowsEntityNotFoundException()
        {
            EmployeeFormDto form = CreateForm();
            form.DepartmentId = 999;
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.employeeService.CreateAsync(form));
        }

        [Test]
        public void CreateAsync_UserAlreadyLinked_ThrowsBusinessRuleViolationException()
        {
            EmployeeFormDto form = CreateForm();
            form.UserId = "user-1";

            this.employeeRepository.Setup(r => r.UserExistsAsync("user-1")).ReturnsAsync(true);
            this.employeeRepository.Setup(r => r.IsUserLinkedAsync("user-1", null)).ReturnsAsync(true);
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.employeeService.CreateAsync(form));
        }

        [Test]
        public async Task EditAsync_ValidForm_ChangesTheEmployee()
        {
            Employee employee = CreateEmployee(5);
            this.employeeRepository.Setup(r => r.GetByIdAsync(5, false)).ReturnsAsync(employee);

            EmployeeFormDto form = CreateForm();
            form.JobTitle = "Team Lead";
            await this.employeeService.EditAsync(5, form);
            Assert.That(employee.JobTitle, Is.EqualTo("Team Lead"));
        }

        [Test]
        public void EditAsync_MissingEmployee_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.employeeService.EditAsync(999, CreateForm()));
        }

        [Test]
        public async Task ToggleDeleteAsync_EmployeeWithoutAssets_DeletesIt()
        {
            Employee employee = CreateEmployee(6);
            this.employeeRepository.Setup(r => r.GetByIdAsync(6, true)).ReturnsAsync(employee);
            bool isDeleted = await this.employeeService.ToggleDeleteAsync(6);
            Assert.That(isDeleted, Is.True);
        }

        [Test]
        public async Task ToggleDeleteAsync_DeletedEmployee_RestoresIt()
        {
            Employee employee = CreateEmployee(7);
            employee.IsDeleted = true;
            this.employeeRepository.Setup(r => r.GetByIdAsync(7, true)).ReturnsAsync(employee);
            bool isDeleted = await this.employeeService.ToggleDeleteAsync(7);
            Assert.That(isDeleted, Is.False);
        }

        [Test]
        public void ToggleDeleteAsync_EmployeeWithAssets_ThrowsBusinessRuleViolationException()
        {
            Employee employee = CreateEmployee(8);
            this.employeeRepository.Setup(r => r.GetByIdAsync(8, true)).ReturnsAsync(employee);
            this.employeeRepository.Setup(r => r.HasActiveAssignmentsAsync(8)).ReturnsAsync(true);
            Assert.ThrowsAsync<BusinessRuleViolationException>(
                () => this.employeeService.ToggleDeleteAsync(8));
        }

        private static Employee CreateEmployee(int id)
        {
            return new Employee
            {
                Id = id,
                FirstName = "Ivan",
                LastName = "Petrov",
                Email = $"employee{id}@company.com",
                JobTitle = "Developer",
                DepartmentId = 1,
            };
        }

        private static EmployeeFormDto CreateForm()
        {
            return new EmployeeFormDto
            {
                FirstName = "New",
                LastName = "Person",
                Email = "new.person@company.com",
                JobTitle = "Developer",
                DepartmentId = 1,
                UserId = null,
            };
        }
    }
}
