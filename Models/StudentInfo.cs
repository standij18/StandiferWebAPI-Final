namespace StandiferWebAPI.Models;

public class StudentInfo
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string CollegeProgram { get; set; } = string.Empty;

    /// <summary>
    /// e.g. Freshman, Sophomore, Junior, Senior
    /// </summary>
    public string YearInProgram { get; set; } = string.Empty;

    public string FavoriteMajorCourse { get; set; } = string.Empty;

    public string FavoriteElectiveCourse { get; set; } = string.Empty;
}
