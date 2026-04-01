using BugTracker.Api.Middleware;
using BugTracker.Application.Interfaces;
using BugTracker.Application.Services;
using BugTracker.Core.Interfaces;
using BugTracker.Infrastructure.Data;
using BugTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BugTrackerDbContext>(options =>
{
    // Use MySQL with Pomelo and enable transient failure resiliency
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)), 
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 10,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null)
    );
});

// 2. Dependency Injection
builder.Services.AddScoped<IBugRepository, BugRepository>();
builder.Services.AddScoped<IBugService, BugService>();

// 3. API Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. CORS (Allow React frontend to call the API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 5. Build Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom Global Exception Handler
app.UseMiddleware<GlobalExceptionMiddleware>();

// app.UseHttpsRedirection();

// Use the CORS policy we defined
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// 6. DB Migration/creation (ensure DB is ready on startup)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BugTrackerDbContext>();
        
        // Retry loop to allow MySQL to fully initialize before creating the database
        int retries = 10;
        while (retries > 0)
        {
            try
            {
                // This will create the database if it doesn't already exist and apply migrations.
                context.Database.EnsureCreated();
                break; // Success!
            }
            catch (Exception)
            {
                retries--;
                if (retries == 0) throw;
                Console.WriteLine($"Waiting for database to be ready... ({retries} retries left)");
                Thread.Sleep(5000); // Wait 5 seconds before next attempt
            }
        }

        // Seed data if the database is empty
        if (!context.Bugs.Any())
        {
            context.Bugs.AddRange(new List<BugTracker.Core.Entities.Bug>
            {
                new BugTracker.Core.Entities.Bug { 
                    Title = "Login issue on mobile", 
                    Description = "Users cannot login using Android devices.", 
                    Status = BugTracker.Core.Enums.BugStatus.Open,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                },
                new BugTracker.Core.Entities.Bug { 
                    Title = "Footer links are broken", 
                    Description = "The privacy policy link in the footer leads to a 404.", 
                    Status = BugTracker.Core.Enums.BugStatus.WorkInProgress,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                },
                new BugTracker.Core.Entities.Bug { 
                    Title = "Database timeout during peak hours", 
                    Description = "We are seeing intermittent connection failures at 9 PM.", 
                    Status = BugTracker.Core.Enums.BugStatus.Hold,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                }
            });
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating/migrating the database.");
    }
}

app.Run();
