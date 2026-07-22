using Application.Todos;
using Application.Todos.Commands;
using Application.Todos.Queries;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/todos")]
public sealed class TodosController : ControllerBase
{
    private readonly GetTodosQueryHandler _getTodosHandler;
    private readonly GetTodoByIdQueryHandler _getTodoByIdHandler;
    private readonly CreateTodoCommandHandler _createTodoHandler;
    private readonly UpdateTodoCommandHandler _updateTodoHandler;
    private readonly DeleteTodoCommandHandler _deleteTodoHandler;
    private readonly CompleteTodoCommandHandler _completeTodoHandler;

    public TodosController(
        GetTodosQueryHandler getTodosHandler,
        GetTodoByIdQueryHandler getTodoByIdHandler,
        CreateTodoCommandHandler createTodoHandler,
        UpdateTodoCommandHandler updateTodoHandler,
        DeleteTodoCommandHandler deleteTodoHandler,
        CompleteTodoCommandHandler completeTodoHandler)
    {
        _getTodosHandler = getTodosHandler;
        _getTodoByIdHandler = getTodoByIdHandler;
        _createTodoHandler = createTodoHandler;
        _updateTodoHandler = updateTodoHandler;
        _deleteTodoHandler = deleteTodoHandler;
        _completeTodoHandler = completeTodoHandler;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var todos = await _getTodosHandler.HandleAsync(
            new GetTodosQuery(),
            cancellationToken);
        var response = todos.Select(MapToResponse).ToList();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var todo = await _getTodoByIdHandler.HandleAsync(
            new GetTodoByIdQuery(id),
            cancellationToken);

        return Ok(MapToResponse(todo));
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(
        CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _createTodoHandler.HandleAsync(
            new CreateTodoCommand(request.Description),
            cancellationToken);
        var response = MapToResponse(todo);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDescription(
        int id,
        UpdateTodoRequest request,
        CancellationToken cancellationToken)
    {
        await _updateTodoHandler.HandleAsync(
            new UpdateTodoCommand(id, request.Description),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _deleteTodoHandler.HandleAsync(
            new DeleteTodoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(
        int id,
        CancellationToken cancellationToken)
    {
        await _completeTodoHandler.HandleAsync(
            new CompleteTodoCommand(id),
            cancellationToken);

        return NoContent();
    }

    private static TodoResponse MapToResponse(TodoDto todo)
    {
        return new TodoResponse(todo.Id, todo.Description, todo.Status);
    }
}
