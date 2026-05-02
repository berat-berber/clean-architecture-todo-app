namespace Domain;

public class Todo
{
    public int Id { get; set; }
    public string Desc { get; set; } = string.Empty;
    public TodoStatus Status { get; set; }

    public Todo(string desc)
    {
        if (string.IsNullOrWhiteSpace(desc))
            throw new Exception("Description cannot be empty.");

        Desc = desc;
        Status = TodoStatus.NotStarted;
    }

    public void Complete()
    {
        if (Status == TodoStatus.Completed)
            throw new Exception("Todo is already completed.");

        Status = TodoStatus.Completed;
    }
}
