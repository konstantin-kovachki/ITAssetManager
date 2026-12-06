using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.ViewModels.Categories
{
    public class CategoryIndexViewModel : IMapFrom<CategoryListDto>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int AssetsCount { get; set; }
    }
}
