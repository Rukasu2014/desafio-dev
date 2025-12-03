using Cnab.Api.Controllers;
using Cnab.Business.Contracts.Interfaces;
using Cnab.Business.Services;
using Cnab.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=cnab;Username=postgres;Password=postgres";

builder.Services.AddDbContext<CnabDbContext>(options =>
    options.UseNpgsql(connectionString));

// Business services
builder.Services.AddScoped<ICnabImportService, CnabImportService>();
builder.Services.AddScoped<IStoreQueryService, StoreQueryService>();

var app = builder.Build();

// Database migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CnabDbContext>();
    await dbContext.Database.MigrateAsync();
}

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

// Serve static files for the frontend
app.UseDefaultFiles();
app.UseStaticFiles();

// Fallback to index.html for SPA
app.MapFallbackToFile("index.html");

await app.RunAsync();
