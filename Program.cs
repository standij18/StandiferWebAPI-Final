using Microsoft.EntityFrameworkCore;
using StandiferWebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// Entity Framework Core – SQLite (Code First)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=standifer.db"));

// NSwag – OpenAPI document + Swagger UI
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Standifer WebAPI";
    config.Description = "ASP.NET Core Web API for Contemporary Programming final project";
    config.Version = "v1";
});

var app = builder.Build();

// ── Auto-migrate + seed on startup ────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ── Middleware ─────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    // Serves the generated OpenAPI JSON at /swagger/v1/swagger.json
    app.UseOpenApi();

    // Serves the Swagger UI at /swagger
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
