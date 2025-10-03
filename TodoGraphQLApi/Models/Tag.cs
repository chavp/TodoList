using System.ComponentModel.DataAnnotations;

namespace TodoGraphQLApi.Models;

public class Tag
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(7)]
    public string Color { get; set; } = "#6c757d"; // Default gray color
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public List<Todo> Todos { get; set; } = new();
}
