namespace TaskManagerCLI;

public class TaskItem
{
    public int Id { get; set; }
    public string? title { get; set; }
    public bool IsCompleted { get; set; }

    public void MarkCompleted()
    {
        IsCompleted = true;
    }
}
