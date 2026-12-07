namespace ITAssetManager.ViewModels.Assignments
{
    public class MyAssetsViewModel
    {
        public string? EmployeeName { get; set; }

        public bool IsLinkedToEmployee => this.EmployeeName != null;

        public IEnumerable<AssignmentIndexViewModel> CurrentAssets { get; set; }
            = new List<AssignmentIndexViewModel>();

        public IEnumerable<AssignmentIndexViewModel> History { get; set; }
            = new List<AssignmentIndexViewModel>();
    }
}
