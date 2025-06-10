using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeDirectory.Models
{
    public class Employeedepartment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DepartmentId")]
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; } 
        public int? Status { get; set; }
    }
}
