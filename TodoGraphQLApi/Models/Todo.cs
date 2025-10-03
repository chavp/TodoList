using System.ComponentModel.DataAnnotations;

namespace TodoGraphQLApi.Models;

public class Todo
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    public bool IsCompleted { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CompletedAt { get; set; }
    
    public Priority Priority { get; set; } = Priority.Medium;
    
    public TodoStatus Status { get; set; } = TodoStatus.Todo;
    
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    
    public List<Tag> Tags { get; set; } = new();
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
