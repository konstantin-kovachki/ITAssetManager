namespace ITAssetManager.ViewModels.Shared
{
    public class PaginationViewModel
    {
        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; } = 1;

        public Dictionary<string, string> RouteValues { get; set; } = new();

        public bool HasPreviousPage => this.PageNumber > 1;

        public bool HasNextPage => this.PageNumber < this.TotalPages;
    }
}
