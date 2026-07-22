using MediatR;

namespace Application.Todos.Queries;

public sealed record GetTodosQuery : IRequest<IReadOnlyList<TodoDto>>;

public sealed class GetTodosQueryHandler
    : IRequestHandler<GetTodosQuery, IReadOnlyList<TodoDto>>
{
    private readonly ITodoRepository _todoRepository;

    public GetTodosQueryHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IReadOnlyList<TodoDto>> Handle(
        GetTodosQuery query,
        CancellationToken cancellationToken)
    {
        var todos = await _todoRepository.GetAllAsync(cancellationToken);

        return todos.Select(TodoMapper.ToDto).ToList();
    }
}
