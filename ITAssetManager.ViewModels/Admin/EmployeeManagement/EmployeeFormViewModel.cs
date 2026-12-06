using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Common;
using ITAssetManager.Services.Models.Employees;
using System.ComponentModel.DataAnnotations;

namespace ITAssetManager.ViewModels.Admin.EmployeeManagement
{
    public class EmployeeFormViewModel : IMapTo<EmployeeFormDto>, IMapFrom<EmployeeFormDto>
    {
        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [StringLength(EntityConstants.EmployeeFirstNameMaxLength,
           MinimumLength = ViewModelValidation.Employee.FirstNameMinLength,
           ErrorMessage = OutputMessages.Common.LengthMessage)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [StringLength(EntityConstants.EmployeeLastNameMaxLength,
            MinimumLength = ViewModelValidation.Employee.LastNameMinLength,
            ErrorMessage = OutputMessages.Common.LengthMessage)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [EmailAddress]
        [StringLength(EntityConstants.EmployeeEmailMaxLength, ErrorMessage = OutputMessages.Common.MaxLengthMessage)]
        public string Email { get; set; } = null!;

        [StringLength(EntityConstants.EmployeeJobTitleMaxLength,
            MinimumLength = ViewModelValidation.Employee.JobTitleMinLength,
            ErrorMessage = OutputMessages.Common.LengthMessage)]
        [Display(Name = "Job title")]
        public string? JobTitle { get; set; }

        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Display(Name = "Login account (optional)")]
        public string? UserId { get; set; }


        public IEnumerable<LookupDto> Departments { get; set; } = new List<LookupDto>();

        public IEnumerable<UserLookupDto> Users { get; set; } = new List<UserLookupDto>();
    }
}
