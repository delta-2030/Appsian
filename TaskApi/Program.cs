using TaskApi.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()
    );
});

var app = builder.Build();
List<TaskItem> tasks = new List<TaskItem>();
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



app.MapGet("/api/tasks", () => tasks);
app.MapPost("/api/tasks", (TaskItem newTask) =>
{
    newTask.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
    tasks.Add(newTask);
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});
app.MapPut("/api/tasks/{id}/toggle", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task == null) return Results.NotFound();
    task.IsCompleted = !task.IsCompleted;
    return Results.Ok(task);
});
app.MapDelete("/api/tasks/{id}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task == null) return Results.NotFound();
    tasks.Remove(task);
    return Results.NoContent();
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
