using Microsoft.EntityFrameworkCore
using MigrationTask.Models;
namespace MigrationTask.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Emmpplloyee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=localhost;Database=EmployeeConsoleDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
