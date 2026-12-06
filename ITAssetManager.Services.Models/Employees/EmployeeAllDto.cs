using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Models.Employees
{
    public class EmployeeAllDto : IMapFrom<Employee>
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? JobTitle { get; set; }

        public string? DepartmentName { get; set; }
    }
}
