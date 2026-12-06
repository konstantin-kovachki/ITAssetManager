using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Employees;


namespace ITAssetManager.ViewModels.Employees
{
    public class EmployeeIndexViewModel : IMapFrom<EmployeeAllDto>
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? JobTitle { get; set; }

        public string? DepartmentName { get; set; }

        public string? UserEmail { get; set; }

        public bool IsDeleted { get; set; }

        public string FullName => $"{this.FirstName} {this.LastName}";
    }
}
