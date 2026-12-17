using System.Reflection;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Controllers
// ---------------------------------------------------------------------------
builder.Services.AddControllers();

// ---------------------------------------------------------------------------
// 2. Database: Entity Framework Core with SQL Server
// ---------------------------------------------------------------------------
// The connection string is read from appsettings.json -> ConnectionStrings:DefaultConnection.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------------------------------------------------------
// 3. Dependency Injection: interface -> implementation (scoped per request)
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ISongService, SongService>();

// ---------------------------------------------------------------------------
// 4. Swagger / OpenAPI UI
// ---------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5",
        Version = "v1",
        Description = "CRUD Web API for the TBL_SONG table (PoliMusic) built with ASP.NET Core + EF Core."
    });

    // Include XML comments from the controller/entity in the Swagger documentation.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 5. HTTP request pipeline
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Expose Swagger JSON and the interactive Swagger UI at /swagger.
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 v1");
        options.RoutePrefix = "swagger"; // UI available at https://localhost:<port>/swagger
    });
}

// Only redirect to HTTPS outside development: in Development the app may run on the plain
// http profile (no https port configured), which otherwise logs "Failed to determine the https port".
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
