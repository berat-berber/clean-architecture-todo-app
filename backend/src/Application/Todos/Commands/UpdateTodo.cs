using MediatR;

namespace Application.Todos.Commands;

public sealed record UpdateTodoCommand(int Id, string Description) : IRequest;

public sealed class UpdateTodoCommandHandler
    : IRequestHandler<UpdateTodoCommand>
{
    private readonly ITodoRepository _todoRepository;

    public UpdateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task Handle(
        UpdateTodoCommand command,
        CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new TodoNotFoundException(command.Id);

        todo.ChangeDescription(command.Description);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }
}
