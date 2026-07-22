using Application.Todos;
using Application.Todos.Commands;
using Application.Todos.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/todos")]
public sealed class TodosController : ControllerBase
{
    private readonly ISender _sender;

    public TodosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var todos = await _sender.Send(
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
        var todo = await _sender.Send(
            new GetTodoByIdQuery(id),
            cancellationToken);

        return Ok(MapToResponse(todo));
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(
        CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _sender.Send(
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
        await _sender.Send(
            new UpdateTodoCommand(id, request.Description),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new DeleteTodoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(
        int id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new CompleteTodoCommand(id),
            cancellationToken);

        return NoContent();
    }

    private static TodoResponse MapToResponse(TodoDto todo)
    {
        return new TodoResponse(todo.Id, todo.Description, todo.Status);
    }
}
