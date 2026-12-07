using ITAssetManager.ViewModels.Shared;
using ITAssetManager.ViewModels.Assignments;

namespace ITAssetManager.ViewModels.Admin.AssignmentManagement
{
    public class AssignmentsManageIndexViewModel
    {
        public bool ActiveOnly { get; set; }

        public int PageNumber { get; set; } = 1;

        public int TotalCount { get; set; }

        public IEnumerable<AssignmentIndexViewModel> Assignments { get; set; }
            = new List<AssignmentIndexViewModel>();

        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
    }
}
