using System.ComponentModel.DataAnnotations;
using GalvanForge.Api.Models;

namespace GalvanForge.Api.Dtos;

public record AlienDto(int Id, string Name, string Species, string Rarity);

public record CreateAlienRequest(
    [property: Required, StringLength(80)] string Name,
    [property: Required, StringLength(80)] string Species,
    Rarity Rarity);

public record CreatePlayerRequest(
    [property: Required, StringLength(60, MinimumLength = 2)] string Name);

public record ScoreRequest(
    [property: Range(1, int.MaxValue)] int PlayerId,
    [property: Required, StringLength(80)] string Mission,
    [property: Range(0, 1_000_000)] int Points);

// Usado pelo SqlQuery do leaderboard: precisa de setters para o EF materializar.
public class LeaderboardRow
{
    public string PlayerName { get; set; } = string.Empty;
    public long TotalPoints { get; set; }
}

public record LeaderboardEntry(int Rank, string PlayerName, long TotalPoints);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
