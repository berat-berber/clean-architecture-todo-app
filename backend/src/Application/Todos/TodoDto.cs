using Domain;

namespace Application.Todos;

public sealed record TodoDto(
    int Id,
    string Description,
    TodoStatus Status);
