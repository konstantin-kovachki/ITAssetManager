using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Categories;
using ITAssetManager.ViewModels.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.ViewModels.Categories
{
    public class CategoryDetailsViewModel : IMapFrom<CategoryDetailsDto>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public IEnumerable<AssetIndexViewModel> Assets { get; set; } = new List<AssetIndexViewModel>();
    }
}
