var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var applications = new List<JobApplication>();

app.MapGet("/api/applications", () => applications);

app.MapPost("/api/applications", (JobApplication newApplication) =>
{
    newApplication.Id = applications.Count + 1;
    applications.Add(newApplication);
    return Results.Created($"/api/applications/{newApplication.Id}", newApplication);
});

app.Run();
