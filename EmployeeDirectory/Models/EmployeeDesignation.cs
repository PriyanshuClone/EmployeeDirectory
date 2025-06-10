using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    public class EmployeeDesignation
    {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("DesignationId")]
            public Guid DesignationId { get; set; }
            public string? DesignationName { get; set; } 
            public int? Status { get; set; }
      
    }
}
