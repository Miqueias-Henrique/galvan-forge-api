namespace GalvanForge.Api.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PlayerAlien> Unlocked { get; } = new();

    // Regra de negócio: o mesmo alien não pode ser desbloqueado duas vezes.
    // Retorna false se o jogador já tinha esse alien.
    public bool Unlock(Alien alien, DateTime nowUtc)
    {
        if (Unlocked.Any(u => u.AlienId == alien.Id))
            return false;

        Unlocked.Add(new PlayerAlien
        {
            PlayerId = Id,
            AlienId = alien.Id,
            Alien = alien,
            UnlockedAtUtc = nowUtc
        });
        return true;
    }
}
