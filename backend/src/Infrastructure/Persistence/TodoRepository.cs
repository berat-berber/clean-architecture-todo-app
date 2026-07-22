using Application.Todos;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _dbContext;

    public TodoRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Todo>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Todos
            .AsNoTracking()
            .OrderBy(todo => todo.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Todo?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Todos
            .FirstOrDefaultAsync(todo => todo.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        Todo todo,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Todos.AddAsync(todo, cancellationToken);
    }

    public void Remove(Todo todo)
    {
        _dbContext.Todos.Remove(todo);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
