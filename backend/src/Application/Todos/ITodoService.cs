namespace Application.Todos;

public interface ITodoService
{
    Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoDto> CreateAsync(string description, CancellationToken cancellationToken = default);
    Task UpdateDescriptionAsync(
        int id,
        string description,
        CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task CompleteAsync(int id, CancellationToken cancellationToken = default);
}
