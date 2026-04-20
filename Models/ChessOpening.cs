namespace StandiferWebAPI.Models;

/// <summary>
/// Represents a chess opening — a hobby-table entry.
/// Each row captures a named opening, its ECO code, the side it favors,
/// the approximate number of moves in the main line, and a personal rating.
/// </summary>
public class ChessOpening
{
    public int Id { get; set; }

    /// <summary>
    /// Name of the opening, e.g. "Sicilian Defense"
    /// </summary>
    public string OpeningName { get; set; } = string.Empty;

    /// <summary>
    /// Encyclopedia of Chess Openings code, e.g. "B20"
    /// </summary>
    public string EcoCode { get; set; } = string.Empty;

    /// <summary>
    /// Which side this opening primarily benefits: White, Black, or Equal
    /// </summary>
    public string FavorsColor { get; set; } = string.Empty;

    /// <summary>
    /// Number of moves in the main theoretical line
    /// </summary>
    public int MainLineMoveCount { get; set; }

    /// <summary>
    /// Personal enjoyment rating out of 10
    /// </summary>
    public int PersonalRating { get; set; }
}
