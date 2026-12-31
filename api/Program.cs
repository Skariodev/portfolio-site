var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://127.0.0.1:5500")));

var app = builder.Build();

app.UseCors();

var projects = new List<Project>
{
    new(1, "Restaurant microservices",
        "A gateway with customer, employee and management services",
        "Node.js, Sequelize, Azure SQL"),
    new(2, "Enshrouded Server", "A self-hosted game server for friends, running in Docker on a Linux VPS", "Docker Compose, Ubuntu, OVHcloud VPS")
};

app.MapGet("/", () => "Portfolio API is running");
app.MapGet("/projects", () => projects);

app.Run();

record Project(int Id, string Name, string Description, string Stack);