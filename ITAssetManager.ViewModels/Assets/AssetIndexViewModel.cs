using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;

namespace ITAssetManager.ViewModels.Assets
{
    public class AssetIndexViewModel : IHaveCustomMappings
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string AssetCategoryName { get; set; } = null!;

        public string DepartmentName { get; set; } = null!;
        public void CreateMappings(IProfileExpression configuration)
        {
            configuration.CreateMap<AssetAllDto, AssetIndexViewModel>()
               .ForMember(vm => vm.Status,
                          opt => opt.MapFrom(dto => dto.Status.ToDisplayName()));
        }
    }
}
