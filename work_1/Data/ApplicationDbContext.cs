using System.Diagnostics.Contracts;
using Microsoft.EntityFrameworkCore;
using work_1.Models.Entities;

namespace work_1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

    }
}
