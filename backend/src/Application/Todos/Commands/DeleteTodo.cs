namespace Application.Todos.Commands;

public sealed record DeleteTodoCommand(int Id);

public sealed class DeleteTodoCommandHandler
{
    private readonly ITodoRepository _todoRepository;

    public DeleteTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task HandleAsync(
        DeleteTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        _todoRepository.Remove(todo);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
