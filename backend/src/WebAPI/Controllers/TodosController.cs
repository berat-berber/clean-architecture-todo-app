using Application.Todos;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/todos")]
public sealed class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var todos = await _todoService.GetAllAsync(cancellationToken);
        var response = todos.Select(MapToResponse).ToList();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var todo = await _todoService.GetByIdAsync(id, cancellationToken);

        return Ok(MapToResponse(todo));
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(
        CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _todoService.CreateAsync(request.Description, cancellationToken);
        var response = MapToResponse(todo);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDescription(
        int id,
        UpdateTodoRequest request,
        CancellationToken cancellationToken)
    {
        await _todoService.UpdateDescriptionAsync(id, request.Description, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _todoService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(
        int id,
        CancellationToken cancellationToken)
    {
        await _todoService.CompleteAsync(id, cancellationToken);

        return NoContent();
    }

    private static TodoResponse MapToResponse(TodoDto todo)
    {
        return new TodoResponse(todo.Id, todo.Description, todo.Status);
    }
}
