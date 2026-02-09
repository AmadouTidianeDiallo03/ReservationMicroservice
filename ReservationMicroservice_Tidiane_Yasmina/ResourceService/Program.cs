using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ResourceService.Data;

var builder = WebApplication.CreateBuilder(args);

// ===========================================
// CONFIGURATION BASE DE DONNÉES
// ===========================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connexion à la base de données non configurée.");

builder.Services.AddDbContext<ResourceDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();

// ===========================================
// CONFIGURATION SWAGGER
// ===========================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Service Ressources",
        Version = "v1",
        Description = "API de gestion des ressources et offres disponibles"
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Initialisation de la base de données
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ResourceDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
