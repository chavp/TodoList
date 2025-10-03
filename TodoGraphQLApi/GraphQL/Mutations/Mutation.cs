using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using TodoGraphQLApi.Data;
using TodoGraphQLApi.Models;
using TodoGraphQLApi.GraphQL.Types;
using Tag = TodoGraphQLApi.Models.Tag;

namespace TodoGraphQLApi.GraphQL.Mutations;

public class Mutation
{
    // Todo mutations
    public async Task<Todo> CreateTodo(TodoDbContext context, CreateTodoInput input)
    {
        var todo = new Todo
        {
            Title = input.Title,
            Description = input.Description,
            Priority = input.Priority,
            Status = input.Status,
            CategoryId = input.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        context.Todos.Add(todo);
        await context.SaveChangesAsync();

        // Load and attach tags if provided
        if (input.TagIds != null && input.TagIds.Any())
        {
            var tags = await context.Tags.Where(t => input.TagIds.Contains(t.Id)).ToListAsync();
            todo.Tags = tags;
            await context.SaveChangesAsync();
        }

        // Load the todo with all related data
        return await context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstAsync(t => t.Id == todo.Id);
    }

    public async Task<Todo?> UpdateTodo(TodoDbContext context, UpdateTodoInput input)
    {
        var todo = await context.Todos
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == input.Id);

        if (todo == null)
            return null;

        if (input.Title != null)
            todo.Title = input.Title;

        if (input.Description != null)
            todo.Description = input.Description;

        if (input.IsCompleted.HasValue)
        {
            todo.IsCompleted = input.IsCompleted.Value;
            todo.CompletedAt = input.IsCompleted.Value ? DateTime.UtcNow : null;
        }

        if (input.Priority.HasValue)
            todo.Priority = input.Priority.Value;

        if (input.Status.HasValue)
        {
            todo.Status = input.Status.Value;
            // Auto-update IsCompleted based on status
            if (input.Status.Value == TodoStatus.Done && !todo.IsCompleted)
            {
                todo.IsCompleted = true;
                todo.CompletedAt = DateTime.UtcNow;
            }
            else if (input.Status.Value != TodoStatus.Done && todo.IsCompleted)
            {
                todo.IsCompleted = false;
                todo.CompletedAt = null;
            }
        }

        if (input.CategoryId.HasValue)
            todo.CategoryId = input.CategoryId.Value;

        // Update tags if provided
        if (input.TagIds != null)
        {
            todo.Tags.Clear();
            if (input.TagIds.Any())
            {
                var tags = await context.Tags.Where(t => input.TagIds.Contains(t.Id)).ToListAsync();
                todo.Tags = tags;
            }
        }

        await context.SaveChangesAsync();

        // Return updated todo with all related data
        return await context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstAsync(t => t.Id == todo.Id);
    }

    public async Task<Todo?> UpdateTodoStatus(TodoDbContext context, UpdateTodoStatusInput input)
    {
        var todo = await context.Todos.FindAsync(input.Id);
        
        if (todo == null)
            return null;

        todo.Status = input.Status;
        
        // Auto-update IsCompleted based on status
        if (input.Status == TodoStatus.Done && !todo.IsCompleted)
        {
            todo.IsCompleted = true;
            todo.CompletedAt = DateTime.UtcNow;
        }
        else if (input.Status != TodoStatus.Done && todo.IsCompleted)
        {
            todo.IsCompleted = false;
            todo.CompletedAt = null;
        }

        await context.SaveChangesAsync();

        // Return updated todo with all related data
        return await context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstAsync(t => t.Id == todo.Id);
    }

    public async Task<bool> DeleteTodo(TodoDbContext context, int id)
    {
        var todo = await context.Todos.FindAsync(id);
        if (todo == null)
            return false;

        context.Todos.Remove(todo);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<Todo?> ToggleTodoCompletion(TodoDbContext context, int id)
    {
        var todo = await context.Todos.FindAsync(id);
        if (todo == null)
            return null;

        todo.IsCompleted = !todo.IsCompleted;
        todo.CompletedAt = todo.IsCompleted ? DateTime.UtcNow : null;

        await context.SaveChangesAsync();

        return await context.Todos
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstAsync(t => t.Id == todo.Id);
    }

    // Category mutations
    public async Task<Category> CreateCategory(TodoDbContext context, CreateCategoryInput input)
    {
        var category = new Category
        {
            Name = input.Name,
            Description = input.Description,
            Color = input.Color,
            CreatedAt = DateTime.UtcNow
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return category;
    }

    public async Task<Category?> UpdateCategory(TodoDbContext context, UpdateCategoryInput input)
    {
        var category = await context.Categories.FindAsync(input.Id);
        if (category == null)
            return null;

        if (input.Name != null)
            category.Name = input.Name;

        if (input.Description != null)
            category.Description = input.Description;

        if (input.Color != null)
            category.Color = input.Color;

        await context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteCategory(TodoDbContext context, int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return false;

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return true;
    }

    // Tag mutations
    public async Task<Tag> CreateTag(TodoDbContext context, CreateTagInput input)
    {
        var tag = new Tag
        {
            Name = input.Name,
            Color = input.Color,
            CreatedAt = DateTime.UtcNow
        };

        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        return tag;
    }

    public async Task<Tag?> UpdateTag(TodoDbContext context, UpdateTagInput input)
    {
        var tag = await context.Tags.FindAsync(input.Id);
        if (tag == null)
            return null;

        if (input.Name != null)
            tag.Name = input.Name;

        if (input.Color != null)
            tag.Color = input.Color;

        await context.SaveChangesAsync();
        return tag;
    }

    public async Task<bool> DeleteTag(TodoDbContext context, int id)
    {
        var tag = await context.Tags.FindAsync(id);
        if (tag == null)
            return false;

        context.Tags.Remove(tag);
        await context.SaveChangesAsync();
        return true;
    }
}
