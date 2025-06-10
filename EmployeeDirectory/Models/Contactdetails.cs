using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EmployeeDirectory.Models
{
    public class Contactdetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeContactDetailsId")]
        public Guid EmployeeContactDetailsId { get; set; }

        public string? PersonalEmailId { get; set; }

        public string? WorkPhoneNo { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]

        [JsonIgnore]
        public Employeedetails Employeedetails { get; set; }
    }
}
