using Microsoft.AspNetCore.Identity;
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
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(EmployeeFirstNameMaxLength)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(EmployeeLastNameMaxLength)]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(EmployeeEmailMaxLength)]
        public string Email { get; set; } = null!;

        [MaxLength(EmployeeJobTitleMaxLength)]
        public string? JobTitle { get; set; }

        public bool IsDeleted { get; set; }


        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        [ForeignKey(nameof(User))]
        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }


        public ICollection<AssetAssignment> Assignments { get; set; } = new HashSet<AssetAssignment>();
    }
}
