using Microsoft.EntityFrameworkCore;
using StandiferWebAPI.Models;

namespace StandiferWebAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<StudentInfo> StudentInfos => Set<StudentInfo>();
    public DbSet<ChessOpening> ChessOpenings => Set<ChessOpening>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Seed: StudentInfo ──────────────────────────────────────────────
        modelBuilder.Entity<StudentInfo>().HasData(
            new StudentInfo
            {
                Id = 1,
                FullName = "Jasmin Standifer",
                CollegeProgram = "University of Cincinnati – Information Technology",
                YearInProgram = "Junior",
                FavoriteMajorCourse = "Database Management II",
                FavoriteElectiveCourse = "Fundamentals of Open Source Web Server Application Development"
            },
            new StudentInfo
            {
                Id = 2,
                FullName = "Alex Rivera",
                CollegeProgram = "University of Cincinnati – Computer Science",
                YearInProgram = "Sophomore",
                FavoriteMajorCourse = "Data Structures",
                FavoriteElectiveCourse = "Introduction to Game Design"
            },
            new StudentInfo
            {
                Id = 3,
                FullName = "Morgan Lee",
                CollegeProgram = "University of Cincinnati – Cybersecurity",
                YearInProgram = "Senior",
                FavoriteMajorCourse = "Network Security",
                FavoriteElectiveCourse = "Digital Forensics"
            },
            new StudentInfo
            {
                Id = 4,
                FullName = "Taylor Brooks",
                CollegeProgram = "University of Cincinnati – Information Technology",
                YearInProgram = "Freshman",
                FavoriteMajorCourse = "Intro to Programming",
                FavoriteElectiveCourse = "Web Design Fundamentals"
            },
            new StudentInfo
            {
                Id = 5,
                FullName = "Jordan Kim",
                CollegeProgram = "University of Cincinnati – Software Engineering",
                YearInProgram = "Junior",
                FavoriteMajorCourse = "Software Architecture",
                FavoriteElectiveCourse = "Mobile App Development"
            }
        );

        // ── Seed: ChessOpenings ────────────────────────────────────────────
        modelBuilder.Entity<ChessOpening>().HasData(
            new ChessOpening
            {
                Id = 1,
                OpeningName = "Sicilian Defense",
                EcoCode = "B20",
                FavorsColor = "Black",
                MainLineMoveCount = 10,
                PersonalRating = 9
            },
            new ChessOpening
            {
                Id = 2,
                OpeningName = "Ruy Lopez",
                EcoCode = "C60",
                FavorsColor = "White",
                MainLineMoveCount = 12,
                PersonalRating = 8
            },
            new ChessOpening
            {
                Id = 3,
                OpeningName = "King's Indian Defense",
                EcoCode = "E60",
                FavorsColor = "Black",
                MainLineMoveCount = 9,
                PersonalRating = 10
            },
            new ChessOpening
            {
                Id = 4,
                OpeningName = "Queen's Gambit",
                EcoCode = "D06",
                FavorsColor = "White",
                MainLineMoveCount = 8,
                PersonalRating = 7
            },
            new ChessOpening
            {
                Id = 5,
                OpeningName = "French Defense",
                EcoCode = "C00",
                FavorsColor = "Equal",
                MainLineMoveCount = 7,
                PersonalRating = 8
            }
        );
    }
}
