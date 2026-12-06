using ITAssetManager.ViewModels.Employees;
using ITAssetManager.ViewModels.Shared;

namespace ITAssetManager.ViewModels.Admin.EmployeeManagement
{
    public class EmployeesManageIndexViewModel
    {
        public string? SearchTerm { get; set; }

        public int PageNumber { get; set; } = 1;

        public int TotalCount { get; set; }

        public IEnumerable<EmployeeIndexViewModel> Employees { get; set; }
            = new List<EmployeeIndexViewModel>();

        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
    }
}
