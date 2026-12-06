using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Departments;
using ITAssetManager.ViewModels.Assets;
using ITAssetManager.ViewModels.Employees;

namespace ITAssetManager.ViewModels.Departments
{
    public class DepartmentDetailsViewModel : IMapFrom<DepartmentDetailsDto>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public IEnumerable<AssetIndexViewModel> Assets { get; set; } = new List<AssetIndexViewModel>();

        public IEnumerable<EmployeeIndexViewModel> Employees { get; set; } = new List<EmployeeIndexViewModel>();
    }
}
