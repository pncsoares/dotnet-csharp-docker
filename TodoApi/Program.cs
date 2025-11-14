using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Mappers;
using TodoApi.Repositories;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDatabase"));

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoMapper, TodoMapper>();

// Add API services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (Environment.GetEnvironmentVariable("ENABLE_SWAGGER") == "true")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => $"API is healthy on {Environment.GetEnvironmentVariable("ENVIRONMENT_SHORT_NAME")}");

// Todo CRUD endpoints
app.MapGet("/api/todos", async (ITodoService todoService) =>
{
    var todos = await todoService.GetAllTodosAsync();
    return Results.Ok(todos);
})
.WithName("GetAllTodos");

app.MapGet("/api/todos/{id:guid}", async (Guid id, ITodoService todoService) =>
{
    var todo = await todoService.GetTodoByIdAsync(id);
    return todo is not null ? Results.Ok(todo) : Results.NotFound();
})
.WithName("GetTodoById");

app.MapPost("/api/todos", async (CreateTodoDto createTodoDto, ITodoService todoService) =>
{
    var todo = await todoService.CreateTodoAsync(createTodoDto);
    return Results.Created($"/api/todos/{todo.Id}", todo);
})
.WithName("CreateTodo");

app.MapPut("/api/todos/{id:guid}", async (Guid id, UpdateTodoDto updateTodoDto, ITodoService todoService) =>
{
    var todo = await todoService.UpdateTodoAsync(id, updateTodoDto);
    return todo is not null ? Results.Ok(todo) : Results.NotFound();
})
.WithName("UpdateTodo");

app.MapDelete("/api/todos/{id:guid}", async (Guid id, ITodoService todoService) =>
{
    var deleted = await todoService.DeleteTodoAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteTodo");

app.Run();
