using Domain;
using MediatR;

namespace Application.Todos.Commands;

public sealed record CreateTodoCommand(string Description) : IRequest<TodoDto>;

public sealed class CreateTodoCommandHandler
    : IRequestHandler<CreateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _todoRepository;

    public CreateTodoCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> Handle(
        CreateTodoCommand command,
        CancellationToken cancellationToken)
    {
        var todo = new Todo(command.Description);

        await _todoRepository.AddAsync(todo, cancellationToken);
        await _todoRepository.SaveChangesAsync(cancellationToken);

        return TodoMapper.ToDto(todo);
    }
}
