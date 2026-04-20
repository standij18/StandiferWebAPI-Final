using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StandiferWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChessOpenings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OpeningName = table.Column<string>(type: "TEXT", nullable: false),
                    EcoCode = table.Column<string>(type: "TEXT", nullable: false),
                    FavorsColor = table.Column<string>(type: "TEXT", nullable: false),
                    MainLineMoveCount = table.Column<int>(type: "INTEGER", nullable: false),
                    PersonalRating = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChessOpenings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    CollegeProgram = table.Column<string>(type: "TEXT", nullable: false),
                    YearInProgram = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteMajorCourse = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteElectiveCourse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentInfos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ChessOpenings",
                columns: new[] { "Id", "EcoCode", "FavorsColor", "MainLineMoveCount", "OpeningName", "PersonalRating" },
                values: new object[,]
                {
                    { 1, "B20", "Black", 10, "Sicilian Defense", 9 },
                    { 2, "C60", "White", 12, "Ruy Lopez", 8 },
                    { 3, "E60", "Black", 9, "King's Indian Defense", 10 },
                    { 4, "D06", "White", 8, "Queen's Gambit", 7 },
                    { 5, "C00", "Equal", 7, "French Defense", 8 }
                });

            migrationBuilder.InsertData(
                table: "StudentInfos",
                columns: new[] { "Id", "CollegeProgram", "FavoriteElectiveCourse", "FavoriteMajorCourse", "FullName", "YearInProgram" },
                values: new object[,]
                {
                    { 1, "University of Cincinnati – Information Technology", "Fundamentals of Open Source Web Server Application Development", "Database Management II", "Jasmin Standifer", "Junior" },
                    { 2, "University of Cincinnati – Computer Science", "Introduction to Game Design", "Data Structures", "Alex Rivera", "Sophomore" },
                    { 3, "University of Cincinnati – Cybersecurity", "Digital Forensics", "Network Security", "Morgan Lee", "Senior" },
                    { 4, "University of Cincinnati – Information Technology", "Web Design Fundamentals", "Intro to Programming", "Taylor Brooks", "Freshman" },
                    { 5, "University of Cincinnati – Software Engineering", "Mobile App Development", "Software Architecture", "Jordan Kim", "Junior" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChessOpenings");

            migrationBuilder.DropTable(
                name: "StudentInfos");
        }
    }
}
