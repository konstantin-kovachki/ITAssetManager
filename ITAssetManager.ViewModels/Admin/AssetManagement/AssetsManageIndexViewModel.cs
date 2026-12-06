using ITAssetManager.ViewModels.Shared;


namespace ITAssetManager.ViewModels.Admin.AssetManagement
{
    public class AssetsManageIndexViewModel
    {
        public string? SearchTerm { get; set; }

        public int PageNumber { get; set; } = 1;

        public int TotalCount { get; set; }

        public IEnumerable<AssetManageViewModel> Assets { get; set; }
            = new List<AssetManageViewModel>();

        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
    }
}
