// See https://aka.ms/new-console-template for more information

using TaskManagerCLI;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

    }
    public static void Run()
    {
        List<TaskItem> tasks = new List<TaskItem>();
        int id = 1;
        bool running = true;

        while (running)
        {
            Console.WriteLine("1. Add | 2 .List | 3. Complete | 4. Exit");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter task title: ");
                    string? title = Console.ReadLine();
                    tasks.Add(new TaskItem { Id = id++, title = title ?? "", IsCompleted = false });
                    break;
                case "2":
                    foreach (var t in tasks)
                    {
                        Console.WriteLine($"{t.Id}. {t.title} -  {(t.IsCompleted ? "Completed" : "Pending")}");
                    }
                    break;
                case "3":
                    Console.Write("Enter task ID to complete: ");
                    int markId = int.Parse(Console.ReadLine());
                    tasks.Find(t => t.Id == markId)?.MarkCompleted();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    throw new InvalidOperationException("Invalid choice. Please select a valid option.");
            }

        }
    }
}
