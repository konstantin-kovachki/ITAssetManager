using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.DataModels
{
    using static ITAssetManager.GCommon.EntityConstants;
    public class AssetAssignment
    {
        [Key]
        public int Id { get; set; }


        [ForeignKey(nameof(Asset))]
        public int AssetId { get; set; }

        public Asset Asset { get; set; } = null!;


        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;


        public DateTime AssignedOn { get; set; }

        public DateTime? ReturnedOn { get; set; }

        [MaxLength(AssignmentNotesMaxLength)]
        public string? Notes { get; set; }
    }
}
