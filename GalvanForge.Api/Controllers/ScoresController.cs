using GalvanForge.Api.Data;
using GalvanForge.Api.Dtos;
using GalvanForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GalvanForge.Api.Controllers;

[ApiController]
[Route("api/scores")]
public class ScoresController(GalvanForgeDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit(ScoreRequest request, CancellationToken ct)
    {
        var playerExists = await db.Players.AnyAsync(p => p.Id == request.PlayerId, ct);
        if (!playerExists) return NotFound();

        db.Scores.Add(new Score
        {
            PlayerId = request.PlayerId,
            Mission = request.Mission,
            Points = request.Points,
            RecordedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);

        return NoContent();
    }
}
