using Domain;

namespace Application.Todos;

public interface ITodoRepository
{
    Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Todo todo, CancellationToken cancellationToken = default);
    void Remove(Todo todo);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
