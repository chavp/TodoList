using Microsoft.EntityFrameworkCore;
using TodoGraphQLApi.Models;
using Tag = TodoGraphQLApi.Models.Tag;

namespace TodoGraphQLApi.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
    }

    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Todo entity
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(500);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.CreatedAt).IsRequired();
            entity.Property(t => t.Priority).HasConversion<int>();

            // Configure relationship with Category
            entity.HasOne(t => t.Category)
                  .WithMany(c => c.Todos)
                  .HasForeignKey(t => t.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Configure many-to-many relationship with Tags
            entity.HasMany(t => t.Tags)
                  .WithMany(tag => tag.Todos)
                  .UsingEntity("TodoTags");
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(500);
            entity.Property(c => c.Color).HasMaxLength(7);
            entity.Property(c => c.CreatedAt).IsRequired();
        });

        // Configure Tag entity
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
            entity.Property(t => t.Color).HasMaxLength(7);
            entity.Property(t => t.CreatedAt).IsRequired();
            
            // Add unique constraint on tag name
            entity.HasIndex(t => t.Name).IsUnique();
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Description = "Work-related tasks", Color = "#007bff", CreatedAt = DateTime.UtcNow },
            new Category { Id = 2, Name = "Personal", Description = "Personal tasks", Color = "#28a745", CreatedAt = DateTime.UtcNow },
            new Category { Id = 3, Name = "Shopping", Description = "Shopping list items", Color = "#ffc107", CreatedAt = DateTime.UtcNow }
        );

        // Seed Tags
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "urgent", Color = "#dc3545", CreatedAt = DateTime.UtcNow },
            new Tag { Id = 2, Name = "meeting", Color = "#6f42c1", CreatedAt = DateTime.UtcNow },
            new Tag { Id = 3, Name = "home", Color = "#fd7e14", CreatedAt = DateTime.UtcNow }
        );

        // Seed Todos
        modelBuilder.Entity<Todo>().HasData(
            new Todo
            {
                Id = 1,
                Title = "Complete project documentation",
                Description = "Write comprehensive documentation for the new GraphQL API",
                IsCompleted = false,
                Priority = Priority.High,
                CategoryId = 1,
                CreatedAt = DateTime.UtcNow
            },
            new Todo
            {
                Id = 2,
                Title = "Buy groceries",
                Description = "Get milk, bread, and eggs from the store",
                IsCompleted = false,
                Priority = Priority.Medium,
                CategoryId = 3,
                CreatedAt = DateTime.UtcNow
            },
            new Todo
            {
                Id = 3,
                Title = "Schedule dentist appointment",
                Description = "Call dentist office to schedule routine checkup",
                IsCompleted = true,
                Priority = Priority.Low,
                CategoryId = 2,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                CompletedAt = DateTime.UtcNow.AddDays(-1)
            }
        );
    }
}
