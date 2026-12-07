using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assignments;
using System.Globalization;

namespace ITAssetManager.ViewModels.Assignments
{
    public class AssignmentIndexViewModel : IHaveCustomMappings
    {
        public int Id { get; set; }

        public int AssetId { get; set; }

        public string AssetName { get; set; } = null!;

        public string AssetSerialNumber { get; set; } = null!;

        public string EmployeeName { get; set; } = null!;

        public string AssignedOn { get; set; } = null!;

        // null while the asset is still with the employee
        public string? ReturnedOn { get; set; }

        public string? Notes { get; set; }

        // Active = not returned yet
        public bool IsActive => this.ReturnedOn == null;

        public void CreateMappings(IProfileExpression configuration)
        {
            configuration.CreateMap<AssignmentAllDto, AssignmentIndexViewModel>()
                .ForMember(vm => vm.EmployeeName,
                           opt => opt.MapFrom(dto => dto.EmployeeFirstName + " " + dto.EmployeeLastName))
                .ForMember(vm => vm.AssignedOn,
                           opt => opt.MapFrom(dto => dto.AssignedOn.ToString(ApplicationConstants.DateFormat, CultureInfo.InvariantCulture)))
                .ForMember(vm => vm.ReturnedOn,
                           opt => opt.MapFrom(dto => dto.ReturnedOn == null
                               ? null
                               : dto.ReturnedOn.Value.ToString(ApplicationConstants.DateFormat, CultureInfo.InvariantCulture)));
        }
    }
}
