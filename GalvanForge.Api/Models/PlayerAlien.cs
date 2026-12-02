namespace GalvanForge.Api.Models;

public class PlayerAlien
{
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public int AlienId { get; set; }
    public Alien Alien { get; set; } = null!;

    public DateTime UnlockedAtUtc { get; set; }
}
