using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Assignments;
using ITAssetManager.Services.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManager.Services.Core
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssetAssignmentRepository assignmentRepository;
        private readonly IAssetRepository assetRepository;
        private readonly IEmployeeRepository employeeRepository;
        private readonly IMapper mapper;

        public AssignmentService(
            IAssetAssignmentRepository assignmentRepository,
            IAssetRepository assetRepository,
            IEmployeeRepository employeeRepository,
            IMapper mapper)
        {
            this.assignmentRepository = assignmentRepository;
            this.assetRepository = assetRepository;
            this.employeeRepository = employeeRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<AssignmentAllDto>> GetAllAsync(bool activeOnly, int pageNumber)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int pageSize = ApplicationConstants.DefaultPageSize;
            int skip = (pageNumber - 1) * pageSize;

            IEnumerable<AssetAssignment> assignments = await this.assignmentRepository
                .GetAllAsync(activeOnly, skip, pageSize);

            return this.mapper.Map<IEnumerable<AssignmentAllDto>>(assignments);
        }

        public async Task<int> GetCountAsync(bool activeOnly)
        {
            return await this.assignmentRepository.CountAsync(activeOnly);
        }

        public async Task AssignAsync(AssignmentFormDto model)
        {
            Asset? asset = await this.assetRepository.GetByIdAsync(model.AssetId, false);

            if (asset == null || asset.Status != AssetStatus.InStorage)
            {
                throw new BusinessRuleViolationException(OutputMessages.Assignment.AssetNotAvailableMessage);
            }
            Employee? employee = await this.employeeRepository.GetByIdAsync(model.EmployeeId, false);

            if (employee == null)
            {
                throw new EntityNotFoundException(OutputMessages.Assignment.EmployeeNotFoundMessage);
            }
            var assignment = new AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = employee.Id,
                AssignedOn = DateTime.Now,
                Notes = model.Notes,
            };

            asset.Status = AssetStatus.InUse;
            bool saved;

            try
            {
                saved = await this.assignmentRepository.AddAsync(assignment);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new BusinessRuleViolationException(OutputMessages.Assignment.ChangedMeanwhileMessage);
            }

            if (!saved)
            {
                throw new EntityPersistFailureException(
                    string.Format(ExceptionMessages.EntityPersistFailureMessage, nameof(AssetAssignment)));
            }
        }

        public async Task ReturnAsync(int assignmentId)
        {
            AssetAssignment? assignment = await this.assignmentRepository.GetByIdAsync(assignmentId);

            if (assignment == null)
            {
                throw new EntityNotFoundException(OutputMessages.Assignment.NotFoundMessage);
            }

            if (assignment.ReturnedOn != null)
            {
                throw new BusinessRuleViolationException(OutputMessages.Assignment.AlreadyReturnedMessage);
            }
            assignment.ReturnedOn = DateTime.Now;
            assignment.Asset.Status = AssetStatus.InStorage;

            bool saved;

            try
            {
                saved = await this.assignmentRepository.UpdateAsync(assignment);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new BusinessRuleViolationException(OutputMessages.Assignment.ChangedMeanwhileMessage);
            }

            if (!saved)
            {
                throw new EntityPersistFailureException(
                    string.Format(ExceptionMessages.EntityPersistFailureMessage, nameof(AssetAssignment)));
            }
        }

        public async Task<IEnumerable<LookupDto>> GetAvailableAssetsAsync()
        {
            IEnumerable<Asset> assets = await this.assignmentRepository.GetAvailableAssetsAsync();
            return assets
                .Select(a => new LookupDto { Id = a.Id, Name = $"{a.Name} ({a.SerialNumber})" })
                .ToList();
        }

        public async Task<IEnumerable<LookupDto>> GetEmployeesAsync()
        {
            IEnumerable<Employee> employees = await this.assignmentRepository.GetEmployeesAsync();

            return employees
                .Select(e => new LookupDto { Id = e.Id, Name = $"{e.FirstName} {e.LastName}" })
                .ToList();
        }

        public async Task<string?> GetEmployeeNameByUserIdAsync(string userId)
        {
            Employee? employee = await this.assignmentRepository.GetEmployeeByUserIdAsync(userId);

            if (employee == null)
            {
                return null;   // this login is not linked to an employee
            }

            return $"{employee.FirstName} {employee.LastName}";
        }

        public async Task<IEnumerable<AssignmentAllDto>> GetByUserIdAsync(string userId)
        {
            IEnumerable<AssetAssignment> assignments = await this.assignmentRepository.GetByUserIdAsync(userId);

            return this.mapper.Map<IEnumerable<AssignmentAllDto>>(assignments);
        }
    }
}
