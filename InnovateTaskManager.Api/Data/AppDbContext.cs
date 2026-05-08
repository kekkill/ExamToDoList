using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<EmployeeTask> EmployeeTasks => Set<EmployeeTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Age)
                .IsRequired();

            entity.Property(x => x.Speciality)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(x => x.EmploymentDate)
                .IsRequired();

            entity.Property(x => x.AvatarFileName)
                .HasMaxLength(255);

            entity.Property(x => x.AvatarContentType)
                .HasMaxLength(100);

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            entity.Property(x => x.UpdatedAtUtc)
                .IsRequired();

            entity.HasMany(x => x.Tasks)
                .WithOne(x => x.Employee)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.Name);

            entity.HasIndex(x => x.Speciality);

            entity.HasIndex(x => x.EmploymentDate);
        });

        modelBuilder.Entity<EmployeeTask>(entity =>
        {
            entity.ToTable("EmployeeTasks");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Description)
                .HasMaxLength(2000);

            entity.Property(x => x.Status)
                .IsRequired();

            entity.Property(x => x.Priority)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            entity.Property(x => x.UpdatedAtUtc)
                .IsRequired();

            entity.HasIndex(x => x.EmployeeId);

            entity.HasIndex(x => x.Status);

            entity.HasIndex(x => x.Priority);

            entity.HasIndex(x => x.DueDate);
        });
    }
}