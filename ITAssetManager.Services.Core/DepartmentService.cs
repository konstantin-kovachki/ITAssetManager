using AutoMapper;
using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<IEnumerable<LookupDto>> GetAllForSelectAsync()
        {
            var departments = await this.departmentRepository.GetAllAsync();

            return this.mapper.Map<IEnumerable<LookupDto>>(departments);
        }
    }
}
