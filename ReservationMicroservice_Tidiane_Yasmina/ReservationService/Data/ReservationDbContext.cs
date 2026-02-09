using Microsoft.EntityFrameworkCore;
using ReservationService.Models;

namespace ReservationService.Data;

public class ReservationDbContext : DbContext
{
    public ReservationDbContext(DbContextOptions<ReservationDbContext> options) : base(options) { }

    public DbSet<Reservation> Reservations { get; set; } = default!;
    public DbSet<ReservationItem> ReservationItems { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Reservation>()
            .Property(r => r.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ReservationItem>()
            .Property(ri => ri.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Reservation>()
            .HasMany(r => r.Items)
            .WithOne(ri => ri.Reservation)
            .HasForeignKey(ri => ri.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
