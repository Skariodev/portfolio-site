using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://127.0.0.1:5500")));

builder.Services.AddDbContext<PortfolioDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.UseCors();

app.MapGet("/", () => "Portfolio API is running");
app.MapGet("/db-check", async (PortfolioDb db) => await db.Database.CanConnectAsync());
app.MapGet("/projects", async (PortfolioDb db) => await db.Projects.OrderBy(p => p.Id).ToListAsync());


app.Run();

record Project(int Id, string Name, string Description, string Stack);

class PortfolioDb(DbContextOptions<PortfolioDb> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
}