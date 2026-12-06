using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Common;
using ITAssetManager.Services.Models.Departments;


namespace ITAssetManager.Services.Core
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IMapper mapper;

        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            this.departmentRepository = departmentRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<DepartmentListDto>> GetAllAsync()
        {
            var departments = await this.departmentRepository.GetAllWithAssetsAndEmployeesAsync();

            return this.mapper.Map<IEnumerable<DepartmentListDto>>(departments);
        }

        public async Task<IEnumerable<LookupDto>> GetAllForSelectAsync()
        {
            var departments = await this.departmentRepository.GetAllAsync();

            return this.mapper.Map<IEnumerable<LookupDto>>(departments);
        }

        public async Task<DepartmentDetailsDto> GetDetailsAsync(int id)
        {
            Department? department = await this.departmentRepository.GetByIdWithAssetsAndEmployeesAsync(id);

            if (department == null)
            {
                throw new EntityNotFoundException(OutputMessages.Department.NotFoundMessage);
            }

            return this.mapper.Map<DepartmentDetailsDto>(department);
        }
    }
}
