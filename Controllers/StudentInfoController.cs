using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StandiferWebAPI.Data;
using StandiferWebAPI.Models;

namespace StandiferWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentInfoController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentInfoController(AppDbContext context)
    {
        _context = context;
    }

    // ── READ ──────────────────────────────────────────────────────────────
    /// <summary>
    /// Returns a single StudentInfo by id.
    /// If id is null or 0, returns the first five records.
    /// </summary>
    [HttpGet("{id?}")]
    public async Task<ActionResult<IEnumerable<StudentInfo>>> Get(int? id)
    {
        if (id == null || id == 0)
        {
            var firstFive = await _context.StudentInfos
                .OrderBy(s => s.Id)
                .Take(5)
                .ToListAsync();
            return Ok(firstFive);
        }

        var student = await _context.StudentInfos.FindAsync(id);
        if (student == null)
            return NotFound($"StudentInfo with id {id} was not found.");

        return Ok(new List<StudentInfo> { student });
    }

    // ── CREATE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Creates a new StudentInfo record.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StudentInfo>> Post([FromBody] StudentInfo student)
    {
        _context.StudentInfos.Add(student);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
    }

    // ── UPDATE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Updates an existing StudentInfo record by id.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] StudentInfo student)
    {
        if (id != student.Id)
            return BadRequest("Route id does not match body id.");

        var existing = await _context.StudentInfos.FindAsync(id);
        if (existing == null)
            return NotFound($"StudentInfo with id {id} was not found.");

        existing.FullName = student.FullName;
        existing.CollegeProgram = student.CollegeProgram;
        existing.YearInProgram = student.YearInProgram;
        existing.FavoriteMajorCourse = student.FavoriteMajorCourse;
        existing.FavoriteElectiveCourse = student.FavoriteElectiveCourse;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ── DELETE ────────────────────────────────────────────────────────────
    /// <summary>
    /// Deletes a StudentInfo record by id.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.StudentInfos.FindAsync(id);
        if (student == null)
            return NotFound($"StudentInfo with id {id} was not found.");

        _context.StudentInfos.Remove(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
