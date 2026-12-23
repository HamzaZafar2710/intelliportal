using IPAP.API.Models;
using IPAP.API.Models.Authorization;
using IPAP.API.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IPAP.API.Data;

public class AppDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Designation> Designations => Set<Designation>();

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(user => user.LastName)
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.Property(role => role.Description)
                .HasMaxLength(500);
        });

        builder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permissions");

            entity.HasKey(permission => permission.Id);

            entity.Property(permission => permission.Key)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(permission => permission.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(permission => permission.Category)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(permission => permission.Description)
                .HasMaxLength(500);

            entity.HasIndex(permission => permission.Key)
                .IsUnique();
        });

        builder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("RolePermissions");

            entity.HasKey(rolePermission => new
            {
                rolePermission.RoleId,
                rolePermission.PermissionId
            });

            entity.HasOne(rolePermission => rolePermission.Role)
                .WithMany(role => role.RolePermissions)
                .HasForeignKey(rolePermission => rolePermission.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rolePermission => rolePermission.Permission)
                .WithMany(permission => permission.RolePermissions)
                .HasForeignKey(rolePermission => rolePermission.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");

            entity.HasKey(department => department.Id);

            entity.Property(department => department.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(department => department.Code)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(department => department.Description)
                .HasMaxLength(500);

            entity.HasIndex(department => department.Code)
                .IsUnique();
        });

        builder.Entity<Designation>(entity =>
        {
            entity.ToTable("Designations");

            entity.HasKey(designation => designation.Id);

            entity.Property(designation => designation.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(designation => designation.Code)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(designation => designation.Description)
                .HasMaxLength(500);

            entity.HasIndex(designation => designation.Code)
                .IsUnique();
        });

        builder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");

            entity.HasKey(employee => employee.Id);

            entity.Property(employee => employee.EmployeeNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(employee => employee.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(employee => employee.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(employee => employee.WorkEmail)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(employee => employee.PhoneNumber)
                .HasMaxLength(30);

            entity.Property(employee => employee.EmploymentStatus)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(employee => employee.EmployeeNumber)
                .IsUnique();

            entity.HasIndex(employee => employee.WorkEmail)
                .IsUnique();

            entity.HasOne(employee => employee.Department)
                .WithMany(department => department.Employees)
                .HasForeignKey(employee => employee.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(employee => employee.Designation)
                .WithMany(designation => designation.Employees)
                .HasForeignKey(employee => employee.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(employee => employee.ApplicationUser)
                .WithOne()
                .HasForeignKey<Employee>(employee => employee.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}