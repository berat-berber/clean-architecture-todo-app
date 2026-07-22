using MediatR;

namespace Application.Todos.Commands;

public sealed record DeleteTodoCommand(int Id) : IRequest;

public sealed class DeleteTodoCommandHandler
    : IRequestHandler<DeleteTodoCommand>
{
    private readonly ITodoRepository _todoRepository;

    public DeleteTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task Handle(
        DeleteTodoCommand command,
        CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        _todoRepository.Remove(todo);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
