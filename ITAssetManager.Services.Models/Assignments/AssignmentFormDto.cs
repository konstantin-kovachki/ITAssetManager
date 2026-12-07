using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Models.Assignments
{
    public class AssignmentFormDto
    {
        public int AssetId { get; set; }

        public int EmployeeId { get; set; }

        public string? Notes { get; set; }
    }
}
