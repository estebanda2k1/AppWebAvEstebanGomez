using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Controllers (REST API endpoints)
builder.Services.AddControllers();

// EF Core DbContext using the SQL Server connection string from appsettings.json.
// The database schema already exists and is never created or modified by the API.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection: register the repository implementation against its interface.
builder.Services.AddScoped<ISongRepository, SongRepository>();

// Swagger / OpenAPI for endpoint documentation and testing.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "PoliMusic - MicroserviceSongV5",
        Version = "v1",
        Description = "REST API for CRUD operations on the TBL_SONG table (BDD_PoliMusic_Song)."
    });
});

var app = builder.Build();

// Enable Swagger UI in every environment for easy testing.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 v1");
    options.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

// Map controller routes (e.g. /api/song)
app.MapControllers();

app.Run();
