using EmployeeDirectory.Models;

namespace EmployeeDirectory.DTOs
{
    public class EmployeePersonalDetailFDto
    {
        public Guid EmployeePersonalDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public int Status { get; set; }
        public Employeedetails Employeedetails { get; set; }
    }
}
