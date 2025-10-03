using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using TodoGraphQLApi.Data;
using TodoGraphQLApi.Models;
using TodoGraphQLApi.GraphQL.Types;
using Tag = TodoGraphQLApi.Models.Tag;

namespace TodoGraphQLApi.GraphQL.Queries;

public class Query
{
    [UsePaging]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Todo> GetTodos(TodoDbContext context)
    {
        return context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags);
    }

    public async Task<Todo?> GetTodoById(TodoDbContext context, int id)
    {
        return await context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    [UsePaging]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Category> GetCategories(TodoDbContext context)
    {
        return context.Categories.Include(c => c.Todos);
    }

    public async Task<Category?> GetCategoryById(TodoDbContext context, int id)
    {
        return await context.Categories
            .Include(c => c.Todos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    [UsePaging]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Tag> GetTags(TodoDbContext context)
    {
        return context.Tags.Include(t => t.Todos);
    }

    public async Task<Tag?> GetTagById(TodoDbContext context, int id)
    {
        return await context.Tags
            .Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    // Statistics queries
    public async Task<TodoStatistics> GetTodoStatistics(TodoDbContext context)
    {
        var total = await context.Todos.CountAsync();
        var completed = await context.Todos.CountAsync(t => t.IsCompleted);
        var pending = total - completed;
        var highPriority = await context.Todos.CountAsync(t => t.Priority == Priority.High || t.Priority == Priority.Critical);

        return new TodoStatistics(total, completed, pending, highPriority);
    }
}

public record TodoStatistics(int Total, int Completed, int Pending, int HighPriority);
