using Microsoft.EntityFrameworkCore;
using PayrollWinFormsApp.Models;

namespace PayrollWinFormsApp;

public class PayrollDbContext : DbContext
{
    private readonly string? _connectionString;

    public PayrollDbContext()
    {
    }

    public PayrollDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Payslip> Payslips => Set<Payslip>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = string.IsNullOrWhiteSpace(_connectionString)
                ? "Server=localhost;Database=PayrollDb;Trusted_Connection=True;TrustServerCertificate=True"
                : _connectionString;

            optionsBuilder.UseSqlServer(
                connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>()
            .HasIndex(c => c.CountryName)
            .IsUnique();

        modelBuilder.Entity<Department>()
            .HasIndex(d => d.Country)
            .IsUnique();

        modelBuilder.Entity<Department>()
            .HasOne(d => d.CountryRef)
            .WithMany(c => c.Departments)
            .HasForeignKey(d => d.Country)
            .HasPrincipalKey(c => c.CountryName);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId);

        modelBuilder.Entity<Payslip>()
            .HasOne(p => p.Employee)
            .WithMany(e => e.Payslips)
            .HasForeignKey(p => p.EmployeeId);
    }
}
