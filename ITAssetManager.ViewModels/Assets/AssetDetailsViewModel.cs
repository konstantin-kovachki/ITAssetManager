using AutoMapper;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;
using System.Globalization;

namespace ITAssetManager.ViewModels.Assets
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    public class AssetDetailsViewModel : IHaveCustomMappings
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public string? Description { get; set; }

        public string Status { get; set; } = null!;

        public string AssetCategoryName { get; set; } = null!;

        public string DepartmentName { get; set; } = null!;

        public string PurchaseDate { get; set; } = null!;

        public string PurchasePrice { get; set; } = null!;

        public void CreateMappings(IProfileExpression configuration)
        {
            configuration.CreateMap<AssetDetailsDto, AssetDetailsViewModel>()
               .ForMember(vm => vm.Status,
                         opt => opt.MapFrom(dto => dto.Status.ToDisplayName()))
               .ForMember(vm => vm.PurchaseDate,
                          opt => opt.MapFrom(dto => dto.PurchaseDate.ToString(DateFormat, CultureInfo.InvariantCulture)))

               .ForMember(vm => vm.PurchasePrice,
                          opt => opt.MapFrom(dto => dto.PurchasePrice.ToString("N2", CultureInfo.InvariantCulture) + " €"));
        }
    }
}
