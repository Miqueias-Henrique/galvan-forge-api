using GalvanForge.Api.Data;
using GalvanForge.Api.Dtos;
using GalvanForge.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GalvanForge.Api.Controllers;

[ApiController]
[Route("api/players")]
public class PlayersController(GalvanForgeDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePlayerRequest request, CancellationToken ct)
    {
        var player = new Player { Name = request.Name };
        db.Players.Add(player);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = player.Id }, new { player.Id, player.Name });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var player = await db.Players
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                Aliens = p.Unlocked.Select(u => new { u.AlienId, AlienName = u.Alien.Name, u.UnlockedAtUtc })
            })
            .FirstOrDefaultAsync(ct);

        return player is null ? NotFound() : Ok(player);
    }

    [HttpPost("{id:int}/aliens/{alienId:int}")]
    public async Task<IActionResult> Unlock(int id, int alienId, CancellationToken ct)
    {
        var player = await db.Players.Include(p => p.Unlocked).FirstOrDefaultAsync(p => p.Id == id, ct);
        if (player is null) return NotFound();

        var alien = await db.Aliens.FindAsync([alienId], ct);
        if (alien is null) return NotFound();

        if (!player.Unlock(alien, DateTime.UtcNow))
        {
            return Problem(
                title: "Alien já desbloqueado",
                detail: "Esse jogador já tem esse alien no inventário.",
                statusCode: StatusCodes.Status409Conflict);
        }

        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
