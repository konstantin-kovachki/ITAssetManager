using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using ITAssetManager.Services.AutoMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITAssetManager.Services.Models.Assets
{
    public class AssetAllDto : IMapFrom<Asset>  
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public AssetStatus Status { get; set; }

        public string AssetCategoryName { get; set; } = null!;

        public string DepartmentName { get; set; } = null!;

        public bool IsDeleted { get; set; }
    }
}
