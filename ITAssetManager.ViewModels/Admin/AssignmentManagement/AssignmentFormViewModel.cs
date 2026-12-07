using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assignments;
using ITAssetManager.Services.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ITAssetManager.ViewModels.Admin.AssignmentManagement
{
    public class AssignmentFormViewModel : IMapTo<AssignmentFormDto>
    {
        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [Display(Name = "Asset")]
        public int? AssetId { get; set; }

        [Required(ErrorMessage = OutputMessages.Common.RequiredMessage)]
        [Display(Name = "Employee")]
        public int? EmployeeId { get; set; }

        [StringLength(EntityConstants.AssignmentNotesMaxLength,
            MinimumLength = ViewModelValidation.Assignment.NotesMinLength,
            ErrorMessage = OutputMessages.Common.LengthMessage)]
        public string? Notes { get; set; }

        public IEnumerable<LookupDto> Assets { get; set; } = new List<LookupDto>();

        public IEnumerable<LookupDto> Employees { get; set; } = new List<LookupDto>();
    }
}
