namespace Application.Todos.Queries;

public sealed record GetTodosQuery;

public sealed class GetTodosQueryHandler
{
    private readonly ITodoRepository _todoRepository;

    public GetTodosQueryHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IReadOnlyList<TodoDto>> HandleAsync(
        GetTodosQuery query,
        CancellationToken cancellationToken = default)
    {
        var todos = await _todoRepository.GetAllAsync(cancellationToken);

        return todos.Select(TodoMapper.ToDto).ToList();
    }
}
