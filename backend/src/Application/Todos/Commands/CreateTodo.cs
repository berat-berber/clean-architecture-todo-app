using Domain;

namespace Application.Todos.Commands;

public sealed record CreateTodoCommand(string Description);

public sealed class CreateTodoCommandHandler
{
    private readonly ITodoRepository _todoRepository;

    public CreateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> HandleAsync(
        CreateTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        var todo = new Todo(command.Description);

        await _todoRepository.AddAsync(todo, cancellationToken);
        await _todoRepository.SaveChangesAsync(cancellationToken);

        return TodoMapper.ToDto(todo);
    }
}
