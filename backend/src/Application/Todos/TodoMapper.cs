using Domain;

namespace Application.Todos;

internal static class TodoMapper
{
    internal static TodoDto ToDto(Todo todo)
    {
        return new TodoDto(todo.Id, todo.Description, todo.Status);
    }
}
