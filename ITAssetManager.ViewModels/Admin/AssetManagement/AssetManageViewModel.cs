using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;

namespace ITAssetManager.ViewModels.Admin.AssetManagement
{
    public class AssetManageViewModel : IHaveCustomMappings
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public string Status { get; set; } = null!;

        public bool IsInUse { get; set; }

        public string AssetCategoryName { get; set; } = null!;

        public string DepartmentName { get; set; } = null!;

        public bool IsDeleted { get; set; }
        public void CreateMappings(IProfileExpression configuration)
        {
            configuration.CreateMap<AssetAllDto, AssetManageViewModel>()
               .ForMember(vm => vm.Status,
                          opt => opt.MapFrom(dto => dto.Status.ToDisplayName()))
               .ForMember(vm => vm.IsInUse,
                          opt => opt.MapFrom(dto => dto.Status == AssetStatus.InUse));
        }
    }
}
