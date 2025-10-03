namespace TodoBlazorClient.Models;

public class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Priority Priority { get; set; }
    public TodoStatus Status { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public List<Tag> Tags { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = "#007bff";
    public DateTime CreatedAt { get; set; }
    public List<Todo> Todos { get; set; } = new();
}

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#6c757d";
    public DateTime CreatedAt { get; set; }
    public List<Todo> Todos { get; set; } = new();
}

public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TodoStatus
{
    Todo = 1,
    InProgress = 2,
    InReview = 3,
    Done = 4
}

public class TodoStatistics
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int HighPriority { get; set; }
}

// Input types for mutations
public class CreateTodoInput
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public TodoStatus Status { get; set; } = TodoStatus.Todo;
    public int? CategoryId { get; set; }
    public List<int>? TagIds { get; set; }
}

public class UpdateTodoInput
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
    public Priority? Priority { get; set; }
    public TodoStatus? Status { get; set; }
    public int? CategoryId { get; set; }
    public List<int>? TagIds { get; set; }
}

public class UpdateTodoStatusInput
{
    public int Id { get; set; }
    public TodoStatus Status { get; set; }
}

public class CreateCategoryInput
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = "#007bff";
}

public class CreateTagInput
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#6c757d";
}