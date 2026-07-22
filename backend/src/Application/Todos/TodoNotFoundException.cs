namespace Application.Todos;

public sealed class TodoNotFoundException : Exception
{
    public int TodoId { get; }

    public TodoNotFoundException(int todoId)
        : base($"Todo with ID '{todoId}' was not found.")
    {
        TodoId = todoId;
    }
}
