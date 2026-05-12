using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.Data;

public sealed class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("UserAccounts");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(x => x.Role)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(x => x.EmployeeId);

            entity.Property(x => x.IsActive)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.HasIndex(x => x.EmployeeId)
                .IsUnique()
                .HasFilter("[EmployeeId] IS NOT NULL");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees", table => table.ExcludeFromMigrations());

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

            entity.HasIndex(x => x.Name);

            entity.HasIndex(x => x.Speciality);

            entity.HasIndex(x => x.EmploymentDate);
        });
    }
}