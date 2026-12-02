using GalvanForge.Api.Data;
using GalvanForge.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GalvanForge.Api.Controllers;

[ApiController]
[Route("api/leaderboard")]
public class LeaderboardController(GalvanForgeDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LeaderboardEntry>>> Top(
        [FromQuery] int top = 10,
        CancellationToken ct = default)
    {
        top = Math.Clamp(top, 1, 100);

        // A agregação roda no SQL Server. A interpolação vira parâmetro, não concatenação.
        var rows = await db.Database.SqlQuery<LeaderboardRow>($"""
            SELECT TOP ({top}) p.Name AS PlayerName, SUM(CAST(s.Points AS BIGINT)) AS TotalPoints
            FROM Scores s
            JOIN Players p ON p.Id = s.PlayerId
            GROUP BY p.Id, p.Name
            ORDER BY TotalPoints DESC
            """).ToListAsync(ct);

        var entries = rows
            .Select((r, i) => new LeaderboardEntry(i + 1, r.PlayerName, r.TotalPoints))
            .ToList();

        return Ok(entries);
    }
}
