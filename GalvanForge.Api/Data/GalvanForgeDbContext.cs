using GalvanForge.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GalvanForge.Api.Data;

public class GalvanForgeDbContext(DbContextOptions<GalvanForgeDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Alien> Aliens => Set<Alien>();
    public DbSet<PlayerAlien> PlayerAliens => Set<PlayerAlien>();
    public DbSet<Score> Scores => Set<Score>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(60).IsRequired();
            e.HasIndex(p => p.Name);
        });

        modelBuilder.Entity<Alien>(e =>
        {
            e.Property(a => a.Name).HasMaxLength(80).IsRequired();
            e.Property(a => a.Species).HasMaxLength(80).IsRequired();
            e.Property(a => a.Rarity).HasConversion<string>().HasMaxLength(20);

            // Dados de exemplo. IDs fixos para o seed ser estável entre migrations.
            e.HasData(
                new Alien { Id = 1, Name = "Upgrade", Species = "Mecamorfo Galvaniano", Rarity = Rarity.Legendary },
                new Alien { Id = 2, Name = "Diamondhead", Species = "Petrosapien", Rarity = Rarity.Rare },
                new Alien { Id = 3, Name = "Heatblast", Species = "Pyronite", Rarity = Rarity.Common },
                new Alien { Id = 4, Name = "Stinkfly", Species = "Lepidopterran", Rarity = Rarity.Common });
        });

        modelBuilder.Entity<PlayerAlien>(e =>
        {
            e.HasKey(pa => new { pa.PlayerId, pa.AlienId });
            e.HasOne(pa => pa.Player)
                .WithMany(p => p.Unlocked)
                .HasForeignKey(pa => pa.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(pa => pa.Alien)
                .WithMany()
                .HasForeignKey(pa => pa.AlienId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Score>(e =>
        {
            e.Property(s => s.Mission).HasMaxLength(80).IsRequired();
            e.HasOne(s => s.Player)
                .WithMany()
                .HasForeignKey(s => s.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(s => new { s.PlayerId, s.Points });
        });
    }
}
