var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var projects = new List<Project>
{
    new(1, "Restaurant microservices",
        "A gateway with customer, employee and management services",
        "Node.js, Sequelize, Azure SQL"),
    new(2, "Enshrouded Server", "A self-hosted game server for friends, running in Docker on a Linux VPS", "Docker Compose, Ubuntu, OVHCloud VPS")
};

app.MapGet("/", () => "Portfolio API is running");
app.MapGet("/projects", () => projects);

app.Run();

record Project(int Id, string Name, string Description, string Stack);