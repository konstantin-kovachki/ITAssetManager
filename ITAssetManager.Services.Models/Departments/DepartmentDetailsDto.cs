using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.Services.Models.Employees;

namespace ITAssetManager.Services.Models.Departments
{
    public class DepartmentDetailsDto : IMapFrom<Department>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public IEnumerable<AssetAllDto> Assets { get; set; } = new List<AssetAllDto>();

        public IEnumerable<EmployeeAllDto> Employees { get; set; } = new List<EmployeeAllDto>();
    }
}
