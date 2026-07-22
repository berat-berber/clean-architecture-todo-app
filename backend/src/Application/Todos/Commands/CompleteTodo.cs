namespace Application.Todos.Commands;

public sealed record CompleteTodoCommand(int Id);

public sealed class CompleteTodoCommandHandler
{
    private readonly ITodoRepository _todoRepository;

    public CompleteTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task HandleAsync(
        CompleteTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        todo.Complete();
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
