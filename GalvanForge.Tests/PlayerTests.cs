using GalvanForge.Api.Models;

namespace GalvanForge.Tests;

public class PlayerTests
{
    private static Alien NewAlien() =>
        new() { Id = 1, Name = "Upgrade", Species = "Mecamorfo Galvaniano", Rarity = Rarity.Legendary };

    [Fact]
    public void Unlock_adiciona_alien_na_primeira_vez()
    {
        var player = new Player { Id = 1, Name = "Ben" };

        var result = player.Unlock(NewAlien(), DateTime.UtcNow);

        Assert.True(result);
        Assert.Single(player.Unlocked);
    }

    [Fact]
    public void Unlock_recusa_alien_repetido()
    {
        var player = new Player { Id = 1, Name = "Ben" };
        var alien = NewAlien();
        player.Unlock(alien, DateTime.UtcNow);

        var second = player.Unlock(alien, DateTime.UtcNow);

        Assert.False(second);
        Assert.Single(player.Unlocked);
    }
}
