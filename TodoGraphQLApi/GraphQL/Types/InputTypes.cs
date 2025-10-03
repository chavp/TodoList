using TodoGraphQLApi.Models;

namespace TodoGraphQLApi.GraphQL.Types;

public record CreateTodoInput(
    string Title,
    string? Description,
    Priority Priority = Priority.Medium,
    TodoStatus Status = TodoStatus.Todo,
    int? CategoryId = null,
    List<int>? TagIds = null
);

public record UpdateTodoInput(
    int Id,
    string? Title = null,
    string? Description = null,
    bool? IsCompleted = null,
    Priority? Priority = null,
    TodoStatus? Status = null,
    int? CategoryId = null,
    List<int>? TagIds = null
);

public record UpdateTodoStatusInput(
    int Id,
    TodoStatus Status
);

public record CreateCategoryInput(
    string Name,
    string? Description = null,
    string Color = "#007bff"
);

public record UpdateCategoryInput(
    int Id,
    string? Name = null,
    string? Description = null,
    string? Color = null
);

public record CreateTagInput(
    string Name,
    string Color = "#6c757d"
);

public record UpdateTagInput(
    int Id,
    string? Name = null,
    string? Color = null
);
