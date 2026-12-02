using GalvanForge.Api.Data;
using GalvanForge.Api.Dtos;
using GalvanForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GalvanForge.Api.Controllers;

[ApiController]
[Route("api/aliens")]
public class AliensController(GalvanForgeDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AlienDto>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Aliens.AsNoTracking().OrderBy(a => a.Id);
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AlienDto(a.Id, a.Name, a.Species, a.Rarity.ToString()))
            .ToListAsync(ct);

        return Ok(new PagedResult<AlienDto>(items, page, pageSize, total));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlienDto>> Get(int id, CancellationToken ct)
    {
        var alien = await db.Aliens.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct);
        return alien is null ? NotFound() : Ok(ToDto(alien));
    }

    [HttpPost]
    public async Task<ActionResult<AlienDto>> Create(CreateAlienRequest request, CancellationToken ct)
    {
        var alien = new Alien { Name = request.Name, Species = request.Species, Rarity = request.Rarity };
        db.Aliens.Add(alien);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = alien.Id }, ToDto(alien));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var alien = await db.Aliens.FindAsync([id], ct);
        if (alien is null) return NotFound();

        db.Aliens.Remove(alien);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static AlienDto ToDto(Alien a) => new(a.Id, a.Name, a.Species, a.Rarity.ToString());
}
