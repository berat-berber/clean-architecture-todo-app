namespace Application.Todos.Queries;

public sealed record GetTodoByIdQuery(int Id);

public sealed class GetTodoByIdQueryHandler
{
    private readonly ITodoRepository _todoRepository;

    public GetTodoByIdQueryHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoDto> HandleAsync(
        GetTodoByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var todo = await _todoRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new TodoNotFoundException(query.Id);

        return TodoMapper.ToDto(todo);
    }
}
