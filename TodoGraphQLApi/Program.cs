using Microsoft.EntityFrameworkCore;
using TodoGraphQLApi.Data;
using TodoGraphQLApi.GraphQL.Queries;
using TodoGraphQLApi.GraphQL.Mutations;

var builder = WebApplication.CreateBuilder(args);

// Add Entity Framework
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

// Add GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting()
    .AddProjections();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline.
app.UseCors();
app.UseRouting();

if (app.Environment.IsDevelopment())
{
    // Enable GraphQL IDE (Banana Cake Pop)
    app.MapGraphQL();
}
else
{
    app.MapGraphQL();
}

app.Run();
