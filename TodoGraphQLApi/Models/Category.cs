using System.ComponentModel.DataAnnotations;

namespace TodoGraphQLApi.Models;

public class Category
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(7)]
    public string Color { get; set; } = "#007bff"; // Default blue color
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public List<Todo> Todos { get; set; } = new();
}
