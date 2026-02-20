using Microsoft.EntityFrameworkCore;
using StudentVibe.Infrastructure.Persistence;
using StudentVibe.Application.Repositories;
using StudentVibe.Infrastructure.Repositories;
using StudentVibe.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext with retry on failure
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));

// Repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
// Application services
builder.Services.AddScoped<StudentService>();

// Ensure infrastructure services are available
// (DbContext already registered above from Infrastructure project)

var app = builder.Build();

// Ensure database is migrated or (for dev) created on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        // Try applying migrations (preferred)
        db.Database.Migrate();
        logger.LogInformation("Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database migration failed. Attempting EnsureCreated() as a fallback for development.");
        try
        {
            var db = services.GetRequiredService<AppDbContext>();
            if (db.Database.EnsureCreated())
            {
                logger.LogInformation("Database and schema created using EnsureCreated().");
            }
            else
            {
                logger.LogInformation("EnsureCreated() did not create the database. Verify database state and connection string.");
            }
        }
        catch (Exception ex2)
        {
            logger.LogError(ex2, "EnsureCreated fallback also failed. Check connection string and SQL Server accessibility.");
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
// Redirect root to Swagger UI for convenience
app.MapGet("/", () => Results.Redirect("/swagger"));
app.Run();