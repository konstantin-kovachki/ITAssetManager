using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.Services.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ITAssetManager.ViewModels.Admin.AssetManagement
{
    using static ITAssetManager.GCommon.EntityConstants;
    using static ITAssetManager.GCommon.OutputMessages.Asset;
    using static ITAssetManager.GCommon.OutputMessages.Common;
    using static ITAssetManager.GCommon.ViewModelValidation.Asset;
    public class AssetFormViewModel : IMapTo<AssetFormDto>, IMapFrom<AssetFormDto>
    {
        [Required(ErrorMessage = RequiredMessage)]
        [StringLength(AssetNameMaxLength, MinimumLength = NameMinLength, ErrorMessage = LengthMessage)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = RequiredMessage)]
        [StringLength(AssetSerialNumberMaxLength, MinimumLength = SerialNumberMinLength, ErrorMessage = LengthMessage)]
        [Display(Name = "Serial number")]
        public string SerialNumber { get; set; } = null!;

        [StringLength(AssetDescriptionMaxLength, MinimumLength = DescriptionMinLength, ErrorMessage = LengthMessage)]
        public string? Description { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [DataType(DataType.Date)]   
        [Display(Name = "Purchase date")]
        public DateTime PurchaseDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = RequiredMessage)]
        [Range(typeof(decimal), PriceMinValue, PriceMaxValue, ErrorMessage = PriceRangeMessage)]
        [Display(Name = "Purchase price (€)")]
        public decimal PurchasePrice { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        public AssetStatus Status { get; set; } = AssetStatus.InStorage;

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Category")]
        public int AssetCategoryId { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        public IEnumerable<LookupDto> Categories { get; set; } = new List<LookupDto>();

        public IEnumerable<LookupDto> Departments { get; set; } = new List<LookupDto>();
        public bool IsStatusLocked => this.Status == AssetStatus.InUse;
    }
}
