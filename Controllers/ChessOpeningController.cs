using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StandiferWebAPI.Data;
using StandiferWebAPI.Models;

namespace StandiferWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChessOpeningController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChessOpeningController(AppDbContext context)
    {
        _context = context;
    }

    // ── READ ──────────────────────────────────────────────────────────────
    /// <summary>
    /// Returns a single ChessOpening by id.
    /// If id is null or 0, returns the first five records.
    /// </summary>
    [HttpGet("{id?}")]
    public async Task<ActionResult<IEnumerable<ChessOpening>>> Get(int? id)
    {
        if (id == null || id == 0)
        {
            var firstFive = await _context.ChessOpenings
                .OrderBy(c => c.Id)
                .Take(5)
                .ToListAsync();
            return Ok(firstFive);
        }

        var opening = await _context.ChessOpenings.FindAsync(id);
        if (opening == null)
            return NotFound($"ChessOpening with id {id} was not found.");

        return Ok(new List<ChessOpening> { opening });
    }

    // ── CREATE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Creates a new ChessOpening record.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ChessOpening>> Post([FromBody] ChessOpening opening)
    {
        _context.ChessOpenings.Add(opening);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = opening.Id }, opening);
    }

    // ── UPDATE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Updates an existing ChessOpening record by id.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] ChessOpening opening)
    {
        if (id != opening.Id)
            return BadRequest("Route id does not match body id.");

        var existing = await _context.ChessOpenings.FindAsync(id);
        if (existing == null)
            return NotFound($"ChessOpening with id {id} was not found.");

        existing.OpeningName = opening.OpeningName;
        existing.EcoCode = opening.EcoCode;
        existing.FavorsColor = opening.FavorsColor;
        existing.MainLineMoveCount = opening.MainLineMoveCount;
        existing.PersonalRating = opening.PersonalRating;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ── DELETE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Deletes a ChessOpening record by id.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var opening = await _context.ChessOpenings.FindAsync(id);
        if (opening == null)
            return NotFound($"ChessOpening with id {id} was not found.");

        _context.ChessOpenings.Remove(opening);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
