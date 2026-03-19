using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Endpoints;
using StockManagement.Api.Extensions;
using StockManagement.Application.Shared;
using StockManagement.Infrastructure.Persistence;
using StockManagement.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddScoped<ICurrentSession, CurrentSession>();

var rawConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=Data/stock-management.db";
var sqliteConnection = new SqliteConnectionStringBuilder(rawConnectionString);

if (!Path.IsPathRooted(sqliteConnection.DataSource))
{
    sqliteConnection.DataSource = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, sqliteConnection.DataSource));
}

var resolvedConnectionString = sqliteConnection.ToString();
var databaseDirectory = Path.GetDirectoryName(sqliteConnection.DataSource);
if (!string.IsNullOrWhiteSpace(databaseDirectory))
{
    Directory.CreateDirectory(databaseDirectory);
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(resolvedConnectionString);
});

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseCors("AllowAll");
app.UseSimpleSessionContext();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapGet("/", () => Results.Ok(new { name = "StockManagement.Api", status = "En ejecucion" }));

app.MapAuthEndpoints();
app.MapDashboardEndpoints();
app.MapSupplierEndpoints();
app.MapUnitOfMeasureEndpoints();
app.MapPaymentTypeEndpoints();
app.MapUserEndpoints();
app.MapProductStatusEndpoints();
app.MapProductEndpoints();
app.MapInventoryLotEndpoints();
app.MapStockEntryEndpoints();
app.MapStockExitEndpoints();

app.Run();



