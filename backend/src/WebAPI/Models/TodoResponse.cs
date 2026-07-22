using Domain;

namespace WebAPI.Models;

public sealed record TodoResponse(
    int Id,
    string Description,
    TodoStatus Status);
