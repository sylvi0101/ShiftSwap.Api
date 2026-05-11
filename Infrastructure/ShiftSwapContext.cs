using Microsoft.EntityFrameworkCore;
using ShiftSwap.Api.Models;

namespace ShiftSwap.Api.Infrastructure;

public class ShiftSwapContext : DbContext
{
    public ShiftSwapContext(DbContextOptions<ShiftSwapContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<SwapRequest> SwapRequests => Set<SwapRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasMany(e => e.Shifts)
                .WithOne(s => s.Employee);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Start)
                .IsRequired();

            entity.Property(s => s.End)
                .IsRequired();
        });

        modelBuilder.Entity<SwapRequest>(entity =>
        {
            entity.HasKey(sr => sr.Id);

            entity.Property(sr => sr.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.HasOne(sr => sr.OfferedShift)
                .WithMany()
                .HasForeignKey(sr => sr.OfferedShiftId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sr => sr.RequestedShift)
                .WithMany()
                .HasForeignKey(sr => sr.RequestedShiftId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}