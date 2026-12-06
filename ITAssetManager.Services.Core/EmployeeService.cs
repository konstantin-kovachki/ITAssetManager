using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Common;
using ITAssetManager.Services.Models.Employees;

namespace ITAssetManager.Services.Core
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly IDepartmentRepository departmentRepository;
        private readonly IMapper mapper;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository,
            IMapper mapper)
        {
            this.employeeRepository = employeeRepository;
            this.departmentRepository = departmentRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeAllDto>> GetAllAsync(string? searchTerm, int pageNumber)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int pageSize = ApplicationConstants.DefaultPageSize;
            int skip = (pageNumber - 1) * pageSize;

            IEnumerable<Employee> employees = await this.employeeRepository
                .GetAllAsync(searchTerm, skip, pageSize);

            return this.mapper.Map<IEnumerable<EmployeeAllDto>>(employees);
        }

        public async Task<int> GetCountAsync(string? searchTerm)
        {
            return await this.employeeRepository.CountAsync(searchTerm);
        }

        public async Task<EmployeeFormDto> GetForEditAsync(int id)
        {
            Employee? employee = await this.employeeRepository.GetByIdAsync(id, includeDeleted: false);

            if (employee == null)
            {
                throw new EntityNotFoundException(OutputMessages.Employee.NotFoundMessage);
            }

            return this.mapper.Map<EmployeeFormDto>(employee);
        }

        public async Task<int> CreateAsync(EmployeeFormDto model)
        {
            await this.CheckFormAsync(model, editedEmployeeId: null);

            Employee employee = this.mapper.Map<Employee>(model);

            bool saved = await this.employeeRepository.AddAsync(employee);

            if (!saved)
            {
                throw new EntityPersistFailureException(ExceptionMessages.EntityPersistFailureMessage);
            }

            return employee.Id;
        }

        public async Task EditAsync(int id, EmployeeFormDto model)
        {
            Employee? employee = await this.employeeRepository.GetByIdAsync(id, includeDeleted: false);

            if (employee == null)
            {
                throw new EntityNotFoundException(OutputMessages.Employee.NotFoundMessage);
            }

            await this.CheckFormAsync(model, editedEmployeeId: id);

            this.mapper.Map(model, employee);   // copy the form values onto the loaded employee

            bool saved = await this.employeeRepository.UpdateAsync(employee);

            if (!saved)
            {
                throw new EntityPersistFailureException(ExceptionMessages.EntityPersistFailureMessage);
            }
        }

        public async Task<bool> ToggleDeleteAsync(int id)
        {
            Employee? employee = await this.employeeRepository.GetByIdAsync(id, includeDeleted: true);

            if (employee == null)
            {
                throw new EntityNotFoundException(OutputMessages.Employee.NotFoundMessage);
            }

            // Rule: an employee who still has assets can't be deleted.
            if (!employee.IsDeleted)
            {
                bool hasAssets = await this.employeeRepository.HasActiveAssignmentsAsync(id);

                if (hasAssets)
                {
                    throw new BusinessRuleViolationException(OutputMessages.Employee.HasAssetsCannotDeleteMessage);
                }
            }

            employee.IsDeleted = !employee.IsDeleted;

            bool saved = await this.employeeRepository.UpdateAsync(employee);

            if (!saved)
            {
                throw new EntityPersistFailureException(ExceptionMessages.EntityPersistFailureMessage);
            }

            return employee.IsDeleted;
        }

        public async Task<IEnumerable<UserLookupDto>> GetFreeUsersAsync(int? employeeId)
        {
            var users = await this.employeeRepository.GetFreeUsersAsync(employeeId);

            return this.mapper.Map<IEnumerable<UserLookupDto>>(users);
        }

        // Checks that need the database. Used by both Create and Edit.
        private async Task CheckFormAsync(EmployeeFormDto model, int? editedEmployeeId)
        {
            bool emailTaken = await this.employeeRepository.EmailExistsAsync(model.Email, editedEmployeeId);

            if (emailTaken)
            {
                string message = string.Format(OutputMessages.Employee.EmailExistsMessage, model.Email);
                throw new EntityAlreadyExistsException(message);
            }

            bool departmentExists = await this.departmentRepository.ExistsAsync(model.DepartmentId);

            if (!departmentExists)
            {
                throw new EntityNotFoundException(OutputMessages.Employee.InvalidDepartmentMessage);
            }

            // The login account is optional – check it only when one was chosen.
            if (!string.IsNullOrEmpty(model.UserId))
            {
                bool userExists = await this.employeeRepository.UserExistsAsync(model.UserId);
                bool userLinked = await this.employeeRepository.IsUserLinkedAsync(model.UserId, editedEmployeeId);

                if (!userExists || userLinked)
                {
                    throw new BusinessRuleViolationException(OutputMessages.Employee.UserAlreadyLinkedMessage);
                }
            }
        }
    }
}
