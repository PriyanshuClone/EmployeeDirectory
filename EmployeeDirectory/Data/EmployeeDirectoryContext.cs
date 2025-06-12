using EmployeeDirectory.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Data
{
    public class EmployeeDirectoryContext : DbContext
    {
        public EmployeeDirectoryContext(DbContextOptions<EmployeeDirectoryContext>options) : base(options) { }

        public DbSet<CompanyBranch> companyBranches { get; set; }
        public DbSet<EmployeePersonalDetails> EmployeePersonalDetails { get; set; }
        public DbSet<Contactdetails> Contactdetails { get; set; }
        public DbSet<Employeedepartment> Employeedepartments { get; set; }
        public DbSet<EmployeeDesignation> EmployeeDesignations { get; set; }
        public DbSet<Employeedetails> Employeedetails { get; set; }

        public DbSet<Company> Companies { get; set; }



    }
}
