namespace Application.Todos.Commands;

public sealed record UpdateTodoCommand(int Id, string Description);

public sealed class UpdateTodoCommandHandler
{
    private readonly ITodoRepository _todoRepository;

    public UpdateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task HandleAsync(
        UpdateTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        todo.ChangeDescription(command.Description);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
