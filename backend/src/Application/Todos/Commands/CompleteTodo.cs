using MediatR;

namespace Application.Todos.Commands;

public sealed record CompleteTodoCommand(int Id) : IRequest;

public sealed class CompleteTodoCommandHandler
    : IRequestHandler<CompleteTodoCommand>
{
    private readonly ITodoRepository _todoRepository;

    public CompleteTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task Handle(
        CompleteTodoCommand command,
        CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        todo.Complete();
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
