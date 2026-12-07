using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;

namespace ITAssetManager.Services.Models.Assignments
{
    public class AssignmentAllDto : IMapFrom<AssetAssignment>
    {
        public int Id { get; set; }

        public int AssetId { get; set; }

        public string AssetName { get; set; } = null!;

        public string AssetSerialNumber { get; set; } = null!;

        public string EmployeeFirstName { get; set; } = null!;

        public string EmployeeLastName { get; set; } = null!;

        public DateTime AssignedOn { get; set; }

        public DateTime? ReturnedOn { get; set; }

        public string? Notes { get; set; }
    }
}
