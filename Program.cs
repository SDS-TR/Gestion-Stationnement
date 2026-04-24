using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using GestionStationnement.Data;
using GestionStationnement.Repositories;
using GestionStationnement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Repository pattern
builder.Services.AddScoped<IVehiculeRepository, VehiculeRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IAuditRepository, AuditRepository>();

// Pricing service
builder.Services.AddScoped<IPricingService, PricingService>();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseDefaultFiles(); // Sert automatiquement index.html à la racine
app.UseStaticFiles();  // Sert les fichiers dans wwwroot
app.UseResponseCaching();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
