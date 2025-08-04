using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace testingApikey
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        //public DbSet<Employee> Employees { get; set; }
        public DbSet<MasterApiKey> MasterApiKeys { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<Employee>().HasData(
        //        new Employee { Id = 1, Name = "John", Salary = 5000, JoiningDate = DateTime.Now },
        //new Employee { Id = 2, Name = "Sara", Salary = 7000, JoiningDate = DateTime.Now }
        //        );
        //}
    }
}
