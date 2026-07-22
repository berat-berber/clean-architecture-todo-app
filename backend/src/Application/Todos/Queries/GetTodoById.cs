using MediatR;

namespace Application.Todos.Queries;

public sealed record GetTodoByIdQuery(int Id) : IRequest<TodoDto>;

public sealed class GetTodoByIdQueryHandler
    : IRequestHandler<GetTodoByIdQuery, TodoDto>
{
    private readonly ITodoRepository _todoRepository;

    public GetTodoByIdQueryHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> Handle(
        GetTodoByIdQuery query,
        CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new TodoNotFoundException(query.Id);

        return TodoMapper.ToDto(todo);
    }
}
