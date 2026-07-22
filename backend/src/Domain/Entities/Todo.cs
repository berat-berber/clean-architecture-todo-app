namespace Domain;

public class Todo
{
    public int Id { get; private set; }
    public string Description { get; private set; }
    public TodoStatus Status { get; private set; }

    public Todo(string description)
    {
        Description = ValidateDescription(description);
        Status = TodoStatus.NotStarted;
    }

    public void ChangeDescription(string description)
    {
        Description = ValidateDescription(description);
    }

    public void Complete()
    {
        if (Status == TodoStatus.Completed)
        {
            throw new InvalidOperationException("Todo is already completed.");
        }

        Status = TodoStatus.Completed;
    }

    private static string ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.", nameof(description));
        }

        return description.Trim();
    }
}
