using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;

namespace ITAssetManager.Services.Models.Employees
{
    public class EmployeeFormDto : IMapFrom<Employee>, IMapTo<Employee>
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? JobTitle { get; set; }

        public int DepartmentId { get; set; }
        public string? UserId { get; set; }
    }
}
