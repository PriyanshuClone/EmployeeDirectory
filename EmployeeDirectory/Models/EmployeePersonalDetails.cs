using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    public class EmployeePersonalDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EmployeePersonalDetailsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employeedetails Employeedetails { get; set; }
        public string? EmployeeDob { get; set; }
        public string? EmployeePhoto { get; set; }

        public int Status { get; set; }


    }
}
