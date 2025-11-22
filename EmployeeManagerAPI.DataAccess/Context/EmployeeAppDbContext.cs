using EmployeeManagerAPI.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerAPI.DataAccess.Context
{
    public class EmployeeManagerAppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public EmployeeManagerAppDbContext(DbContextOptions<EmployeeManagerAppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId);


            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(m => m.Subordinates) 
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Department>()
                .HasIndex(e => e.Code).IsUnique();
            modelBuilder.Entity<Employee>().HasIndex(e => e.Email).IsUnique();

        }
    }
}
