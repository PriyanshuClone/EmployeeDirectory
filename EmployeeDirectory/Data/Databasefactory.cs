using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EmployeeDirectory.Data
{
    public class Databasefactory : IDesignTimeDbContextFactory<EmployeeDirectoryContext>

    {
        public EmployeeDirectoryContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.Development.json")
                            .Build();

            var optionsBuilder = new DbContextOptionsBuilder<EmployeeDirectoryContext>();
            var connectionString = configuration.GetConnectionString("EmployeedirectoryConnection");

            optionsBuilder.UseSqlServer(connectionString);

            return new EmployeeDirectoryContext(optionsBuilder.Options);
        }
    }
}
