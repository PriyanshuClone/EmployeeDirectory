using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyId")]
        public Guid CompanyId { get; set; }

        [Required]
        public string CompanyName { get; set; }

        public string CompanyCode { get; set; 



    }
}
