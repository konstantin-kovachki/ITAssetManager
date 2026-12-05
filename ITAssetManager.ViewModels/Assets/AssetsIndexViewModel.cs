using ITAssetManager.GCommon;
using ITAssetManager.ViewModels.Shared;

namespace ITAssetManager.ViewModels.Assets
{
    public class AssetsIndexViewModel
    {
        public string? SearchTerm { get; set; }

        public AssetStatus? Status { get; set; }

        public int PageNumber { get; set; } = 1;

        public int TotalCount { get; set; }

        public IEnumerable<AssetIndexViewModel> Assets { get; set; }
            = new List<AssetIndexViewModel>();

        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
    }
}
