using Domain;

namespace Application.Todos;

public sealed class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IReadOnlyList<TodoDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var todos = await _todoRepository.GetAllAsync(cancellationToken);

        return todos.Select(MapToDto).ToList();
    }

    public async Task<TodoDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoOrThrowAsync(id, cancellationToken);

        return MapToDto(todo);
    }

    public async Task<TodoDto> CreateAsync(
        string description,
        CancellationToken cancellationToken = default)
    {
        var todo = new Todo(description);

        await _todoRepository.AddAsync(todo, cancellationToken);
        await _todoRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(todo);
    }

    public async Task UpdateDescriptionAsync(
        int id,
        string description,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoOrThrowAsync(id, cancellationToken);

        todo.ChangeDescription(description);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoOrThrowAsync(id, cancellationToken);

        _todoRepository.Remove(todo);
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task CompleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoOrThrowAsync(id, cancellationToken);

        todo.Complete();
        await _todoRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Todo> GetTodoOrThrowAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(id, cancellationToken);

        return todo ?? throw new TodoNotFoundException(id);
    }

    private static TodoDto MapToDto(Todo todo)
    {
        return new TodoDto(todo.Id, todo.Description, todo.Status);
    }
}
