using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Models.Categories
{
    public class CategoryDetailsDto : IMapFrom<AssetCategory>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public IEnumerable<AssetAllDto> Assets { get; set; } = new List<AssetAllDto>();
    }
}
