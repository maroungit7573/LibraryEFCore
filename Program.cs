using LibraryManagementEF.Data;
using LibraryManagementEF.Services;
using LibraryManagementEF.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(connectionString)
           .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<LibraryService>();
builder.Services.AddScoped<ConsoleApp>();

var host = builder.Build();

using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

// Seed (idempotent — only runs on first launch)
var db = services.GetRequiredService<LibraryDbContext>();
await SeedData.PopulateAsync(db);

// Run the menu
var app = services.GetRequiredService<ConsoleApp>();
await app.RunAsync();