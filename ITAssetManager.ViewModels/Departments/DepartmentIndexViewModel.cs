using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.ViewModels.Departments
{
    public class DepartmentIndexViewModel : IMapFrom<DepartmentListDto>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int AssetsCount { get; set; }

        public int EmployeesCount { get; set; }
    }
}
