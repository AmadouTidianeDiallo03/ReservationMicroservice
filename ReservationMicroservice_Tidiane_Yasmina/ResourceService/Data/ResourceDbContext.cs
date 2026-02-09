using Microsoft.EntityFrameworkCore;
using ResourceService.Models;

namespace ResourceService.Data;

public class ResourceDbContext : DbContext
{
    public ResourceDbContext(DbContextOptions<ResourceDbContext> options) : base(options) { }

    public DbSet<Resource> Resources { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Resource>()
            .Property(r => r.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Resource>().HasData(
            new Resource
            {
                Id = 1,
                Title = "Séance Cinéma - Film Action",
                Category = "Cinéma",
                Location = "Complexe Cinématographique - Salle 1",
                Price = 14.99m,
                ImageUrl = "https://picsum.photos/seed/film1/600/400",
                DateTimeUtc = new DateTime(2025, 02, 01, 18, 00, 00, DateTimeKind.Utc),
                Capacity = 100,
                Booked = 0
            },
            new Resource
            {
                Id = 2,
                Title = "Séance Cinéma - Comédie Française",
                Category = "Cinéma",
                Location = "Complexe Cinématographique - Salle 2",
                Price = 12.99m,
                ImageUrl = "https://picsum.photos/seed/film2/600/400",
                DateTimeUtc = new DateTime(2025, 02, 02, 18, 00, 00, DateTimeKind.Utc),
                Capacity = 80,
                Booked = 0
            },
            new Resource
            {
                Id = 3,
                Title = "Accès Salle de Sport - Créneau Soir",
                Category = "Sport",
                Location = "Centre Sportif Municipal",
                Price = 9.99m,
                ImageUrl = "https://picsum.photos/seed/sport1/600/400",
                DateTimeUtc = new DateTime(2025, 02, 03, 18, 00, 00, DateTimeKind.Utc),
                Capacity = 20,
                Booked = 0
            },
            new Resource
            {
                Id = 4,
                Title = "Spectacle Musical - Groupe Local",
                Category = "Concert",
                Location = "Salle de Spectacles",
                Price = 49.99m,
                ImageUrl = "https://picsum.photos/seed/concert1/600/400",
                DateTimeUtc = new DateTime(2025, 03, 15, 20, 00, 00, DateTimeKind.Utc),
                Capacity = 500,
                Booked = 0
            }
        );
    }
}
