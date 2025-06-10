using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    public class CompanyBranch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyBranchId")]
        public Guid CompanyBranchId { get; set; }
        public string? CompanyBranchName { get; set; }
    }
}
