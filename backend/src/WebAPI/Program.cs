using System.Text.Json.Serialization;
using Application.Todos;
using Application.Todos.Commands;
using Application.Todos.Queries;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using WebAPI.Errors;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("Connection string 'PostgreSQL' was not found.");

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<GetTodosQueryHandler>();
builder.Services.AddScoped<GetTodoByIdQueryHandler>();
builder.Services.AddScoped<CreateTodoCommandHandler>();
builder.Services.AddScoped<UpdateTodoCommandHandler>();
builder.Services.AddScoped<DeleteTodoCommandHandler>();
builder.Services.AddScoped<CompleteTodoCommandHandler>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program;
