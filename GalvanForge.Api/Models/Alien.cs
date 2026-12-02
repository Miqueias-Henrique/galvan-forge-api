namespace GalvanForge.Api.Models;

public enum Rarity
{
    Common,
    Rare,
    Legendary
}

public class Alien
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public Rarity Rarity { get; set; }
}
