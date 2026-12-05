using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;

namespace ITAssetManager.Services.Models.Assets
{
    public class AssetFormDto : IMapFrom<Asset>, IMapTo<Asset>
    {
        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal PurchasePrice { get; set; }

        public AssetStatus Status { get; set; }

        public int AssetCategoryId { get; set; }

        public int DepartmentId { get; set; }
    }
}
