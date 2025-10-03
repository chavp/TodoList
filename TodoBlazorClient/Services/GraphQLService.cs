using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TodoBlazorClient.Models;

namespace TodoBlazorClient.Services;

public class GraphQLService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public GraphQLService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Converters = { 
                new PriorityJsonConverter(),
                new NullablePriorityJsonConverter(),
                new TodoStatusJsonConverter(),
                new NullableTodoStatusJsonConverter()
            }
        };
    }

    private async Task<T> SendQueryAsync<T>(string query, object? variables = null) where T : class
    {
        var request = new
        {
            query = query,
            variables = variables
        };

        var json = JsonSerializer.Serialize(request, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("http://localhost:5056/graphql", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<GraphQLResponse<T>>(responseJson, _jsonOptions);
        
        if (result?.Errors != null && result.Errors.Any())
        {
            throw new Exception($"GraphQL errors: {string.Join(", ", result.Errors.Select(e => e.Message))}");
        }

        return result?.Data ?? throw new Exception("No data received");
    }

    // Statistics
    public async Task<TodoStatistics?> GetTodoStatisticsAsync()
    {
        const string query = @"
            query {
                todoStatistics {
                    total
                    completed
                    pending
                    highPriority
                }
            }";

        var result = await SendQueryAsync<TodoStatisticsResult>(query);
        return result?.TodoStatistics;
    }

    // Todos
    public async Task<List<Todo>> GetTodosAsync(int first = 50)
    {
        const string query = @"
            query GetTodos($first: Int!) {
                todos(first: $first) {
                    nodes {
                        id
                        title
                        description
                        isCompleted
                        priority
                        status
                        createdAt
                        completedAt
                        categoryId
                        category {
                            id
                            name
                            color
                        }
                        tags {
                            id
                            name
                            color
                        }
                    }
                }
            }";

        var variables = new { first };
        var result = await SendQueryAsync<TodosResult>(query, variables);
        return result?.Todos?.Nodes ?? new List<Todo>();
    }

    public async Task<Todo?> GetTodoByIdAsync(int id)
    {
        const string query = @"
            query GetTodoById($id: Int!) {
                todoById(id: $id) {
                    id
                    title
                    description
                    isCompleted
                    priority
                    createdAt
                    completedAt
                    categoryId
                    category {
                        id
                        name
                        color
                    }
                    tags {
                        id
                        name
                        color
                    }
                }
            }";

        var variables = new { id };
        var result = await SendQueryAsync<TodoResult>(query, variables);
        return result?.TodoById;
    }

    public async Task<Todo?> CreateTodoAsync(CreateTodoInput input)
    {
        const string mutation = @"
            mutation CreateTodo($input: CreateTodoInput!) {
                createTodo(input: $input) {
                    id
                    title
                    description
                    isCompleted
                    priority
                    createdAt
                    categoryId
                    category {
                        id
                        name
                        color
                    }
                    tags {
                        id
                        name
                        color
                    }
                }
            }";

        var variables = new { input };
        var result = await SendQueryAsync<CreateTodoResult>(mutation, variables);
        return result?.CreateTodo;
    }

    public async Task<Todo?> UpdateTodoAsync(UpdateTodoInput input)
    {
        const string mutation = @"
            mutation UpdateTodo($input: UpdateTodoInput!) {
                updateTodo(input: $input) {
                    id
                    title
                    description
                    isCompleted
                    priority
                    createdAt
                    completedAt
                    categoryId
                    category {
                        id
                        name
                        color
                    }
                    tags {
                        id
                        name
                        color
                    }
                }
            }";

        var variables = new { input };
        var result = await SendQueryAsync<UpdateTodoResult>(mutation, variables);
        return result?.UpdateTodo;
    }

    public async Task<Todo?> ToggleTodoCompletionAsync(int id)
    {
        const string mutation = @"
            mutation ToggleTodoCompletion($id: Int!) {
                toggleTodoCompletion(id: $id) {
                    id
                    title
                    isCompleted
                    completedAt
                }
            }";

        var variables = new { id };
        var result = await SendQueryAsync<ToggleTodoResult>(mutation, variables);
        return result?.ToggleTodoCompletion;
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        const string mutation = @"
            mutation DeleteTodo($id: Int!) {
                deleteTodo(id: $id)
            }";

        var variables = new { id };
        var result = await SendQueryAsync<DeleteTodoResult>(mutation, variables);
        return result?.DeleteTodo ?? false;
    }

    public async Task<Todo?> UpdateTodoStatusAsync(int id, TodoStatus status)
    {
        const string mutation = @"
            mutation UpdateTodoStatus($input: UpdateTodoStatusInput!) {
                updateTodoStatus(input: $input) {
                    id
                    status
                }
            }";

        var input = new UpdateTodoStatusInput { Id = id, Status = status };
        var variables = new { input };
        var result = await SendQueryAsync<UpdateTodoStatusResult>(mutation, variables);
        return result?.UpdateTodoStatus;
    }

    // Categories
    public async Task<List<Category>> GetCategoriesAsync()
    {
        const string query = @"
            query {
                categories {
                    nodes {
                        id
                        name
                        description
                        color
                        createdAt
                    }
                }
            }";

        var result = await SendQueryAsync<CategoriesResult>(query);
        return result?.Categories?.Nodes ?? new List<Category>();
    }

    public async Task<Category?> CreateCategoryAsync(CreateCategoryInput input)
    {
        const string mutation = @"
            mutation CreateCategory($input: CreateCategoryInput!) {
                createCategory(input: $input) {
                    id
                    name
                    description
                    color
                    createdAt
                }
            }";

        var variables = new { input };
        var result = await SendQueryAsync<CreateCategoryResult>(mutation, variables);
        return result?.CreateCategory;
    }

    // Tags
    public async Task<List<Tag>> GetTagsAsync()
    {
        const string query = @"
            query {
                tags {
                    nodes {
                        id
                        name
                        color
                        createdAt
                    }
                }
            }";

        var result = await SendQueryAsync<TagsResult>(query);
        return result?.Tags?.Nodes ?? new List<Tag>();
    }

    public async Task<Tag?> CreateTagAsync(CreateTagInput input)
    {
        const string mutation = @"
            mutation CreateTag($input: CreateTagInput!) {
                createTag(input: $input) {
                    id
                    name
                    color
                    createdAt
                }
            }";

        var variables = new { input };
        var result = await SendQueryAsync<CreateTagResult>(mutation, variables);
        return result?.CreateTag;
    }
}

// Response wrapper classes
public class GraphQLResponse<T>
{
    public T? Data { get; set; }
    public List<GraphQLError>? Errors { get; set; }
}

public class GraphQLError
{
    public string Message { get; set; } = string.Empty;
}

// Result wrapper classes
public class TodoStatisticsResult
{
    public TodoStatistics? TodoStatistics { get; set; }
}

public class TodosResult
{
    public TodoConnection? Todos { get; set; }
}

public class TodoConnection
{
    public List<Todo>? Nodes { get; set; }
}

public class TodoResult
{
    public Todo? TodoById { get; set; }
}

public class CreateTodoResult
{
    public Todo? CreateTodo { get; set; }
}

public class UpdateTodoResult
{
    public Todo? UpdateTodo { get; set; }
}

public class ToggleTodoResult
{
    public Todo? ToggleTodoCompletion { get; set; }
}

public class DeleteTodoResult
{
    public bool DeleteTodo { get; set; }
}

public class UpdateTodoStatusResult
{
    public Todo? UpdateTodoStatus { get; set; }
}

public class CategoriesResult
{
    public CategoryConnection? Categories { get; set; }
}

public class CategoryConnection
{
    public List<Category>? Nodes { get; set; }
}

public class CreateCategoryResult
{
    public Category? CreateCategory { get; set; }
}

public class TagsResult
{
    public TagConnection? Tags { get; set; }
}

public class TagConnection
{
    public List<Tag>? Nodes { get; set; }
}

public class CreateTagResult
{
    public Tag? CreateTag { get; set; }
}

// Custom JSON converter for Priority enum to handle GraphQL uppercase values
public class PriorityJsonConverter : JsonConverter<Priority>
{
    public override Priority Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return value?.ToUpper() switch
        {
            "LOW" => Priority.Low,
            "MEDIUM" => Priority.Medium,
            "HIGH" => Priority.High,
            "CRITICAL" => Priority.Critical,
            _ => Priority.Medium // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, Priority value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString().ToUpper());
    }
}

// Custom JSON converter for nullable Priority enum
public class NullablePriorityJsonConverter : JsonConverter<Priority?>
{
    public override Priority? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        var value = reader.GetString();
        return value?.ToUpper() switch
        {
            "LOW" => Priority.Low,
            "MEDIUM" => Priority.Medium,
            "HIGH" => Priority.High,
            "CRITICAL" => Priority.Critical,
            _ => Priority.Medium // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, Priority? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(value.Value.ToString().ToUpper());
        else
            writer.WriteNullValue();
    }
}

// Custom JSON converter for TodoStatus enum to handle GraphQL uppercase values
public class TodoStatusJsonConverter : JsonConverter<TodoStatus>
{
    public override TodoStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return value?.ToUpper() switch
        {
            "TODO" => TodoStatus.Todo,
            "INPROGRESS" => TodoStatus.InProgress,
            "IN_PROGRESS" => TodoStatus.InProgress,
            "INREVIEW" => TodoStatus.InReview,
            "IN_REVIEW" => TodoStatus.InReview,
            "DONE" => TodoStatus.Done,
            _ => TodoStatus.Todo // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, TodoStatus value, JsonSerializerOptions options)
    {
        var stringValue = value switch
        {
            TodoStatus.Todo => "TODO",
            TodoStatus.InProgress => "IN_PROGRESS",
            TodoStatus.InReview => "IN_REVIEW", 
            TodoStatus.Done => "DONE",
            _ => "TODO"
        };
        writer.WriteStringValue(stringValue);
    }
}

// Custom JSON converter for nullable TodoStatus enum
public class NullableTodoStatusJsonConverter : JsonConverter<TodoStatus?>
{
    public override TodoStatus? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        var value = reader.GetString();
        return value?.ToUpper() switch
        {
            "TODO" => TodoStatus.Todo,
            "INPROGRESS" => TodoStatus.InProgress,
            "IN_PROGRESS" => TodoStatus.InProgress,
            "INREVIEW" => TodoStatus.InReview,
            "IN_REVIEW" => TodoStatus.InReview,
            "DONE" => TodoStatus.Done,
            _ => TodoStatus.Todo // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, TodoStatus? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            var stringValue = value.Value switch
            {
                TodoStatus.Todo => "TODO",
                TodoStatus.InProgress => "IN_PROGRESS",
                TodoStatus.InReview => "IN_REVIEW",
                TodoStatus.Done => "DONE",
                _ => "TODO"
            };
            writer.WriteStringValue(stringValue);
        }
        else
            writer.WriteNullValue();
    }
}