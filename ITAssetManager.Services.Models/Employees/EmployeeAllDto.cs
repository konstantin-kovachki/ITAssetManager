using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;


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

        public string? UserEmail { get; set; }

        public bool IsDeleted { get; set; }
    }
}
