# Todo GraphQL API

A comprehensive Todo list GraphQL API built with .NET 10, Hot Chocolate GraphQL server, and Entity Framework Core.

## Features

- **Complete CRUD Operations** for Todos, Categories, and Tags
- **GraphQL Query and Mutation Support**
- **Filtering, Sorting, and Pagination**
- **Relationships** between Todos, Categories, and Tags
- **Priority System** (Low, Medium, High, Critical)
- **Statistics Queries**
- **In-Memory Database** for quick testing

## Getting Started

### Prerequisites

- .NET 10 SDK
- Any HTTP client or GraphQL IDE

### Running the Application

1. Clone this repository
2. Navigate to the TodoGraphQLApi directory
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser to http://localhost:5056/graphql to access the GraphQL IDE

## GraphQL Schema

### Data Models

#### Todo
- `id`: Int!
- `title`: String! (max 500 chars)
- `description`: String (max 2000 chars)
- `isCompleted`: Boolean!
- `createdAt`: DateTime!
- `completedAt`: DateTime
- `priority`: Priority! (Low, Medium, High, Critical)
- `categoryId`: Int
- `category`: Category
- `tags`: [Tag!]!

#### Category
- `id`: Int!
- `name`: String! (max 100 chars)
- `description`: String (max 500 chars)
- `color`: String! (hex color, default: #007bff)
- `createdAt`: DateTime!
- `todos`: [Todo!]!

#### Tag
- `id`: Int!
- `name`: String! (max 50 chars, unique)
- `color`: String! (hex color, default: #6c757d)
- `createdAt`: DateTime!
- `todos`: [Todo!]!

## Example GraphQL Queries

### Queries

#### Get All Todos with Filtering and Pagination
```graphql
query {
  todos(
    first: 10
    where: { isCompleted: { eq: false } }
    order: { createdAt: DESC }
  ) {
    nodes {
      id
      title
      description
      isCompleted
      priority
      createdAt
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
    pageInfo {
      hasNextPage
      hasPreviousPage
    }
  }
}
```

#### Get Todo by ID
```graphql
query {
  todoById(id: 1) {
    id
    title
    description
    isCompleted
    priority
    createdAt
    completedAt
    category {
      name
      color
    }
    tags {
      name
      color
    }
  }
}
```

#### Get Todo Statistics
```graphql
query {
  todoStatistics {
    total
    completed
    pending
    highPriority
  }
}
```

#### Get Categories with Their Todos
```graphql
query {
  categories {
    id
    name
    description
    color
    todos {
      id
      title
      isCompleted
      priority
    }
  }
}
```

#### Filter Todos by Multiple Criteria
```graphql
query {
  todosByFilter(
    filter: {
      isCompleted: false
      priority: HIGH
      createdAfter: "2024-01-01T00:00:00Z"
      tagIds: [1, 2]
    }
  ) {
    id
    title
    priority
    createdAt
    tags {
      name
    }
  }
}
```

### Mutations

#### Create a New Todo
```graphql
mutation {
  createTodo(
    input: {
      title: "Complete project documentation"
      description: "Write comprehensive docs for the GraphQL API"
      priority: HIGH
      categoryId: 1
      tagIds: [1, 2]
    }
  ) {
    id
    title
    description
    priority
    category {
      name
    }
    tags {
      name
    }
  }
}
```

#### Update a Todo
```graphql
mutation {
  updateTodo(
    input: {
      id: 1
      title: "Updated todo title"
      isCompleted: true
      priority: LOW
    }
  ) {
    id
    title
    isCompleted
    completedAt
    priority
  }
}
```

#### Toggle Todo Completion
```graphql
mutation {
  toggleTodoCompletion(id: 1) {
    id
    isCompleted
    completedAt
  }
}
```

#### Create a Category
```graphql
mutation {
  createCategory(
    input: {
      name: "Health"
      description: "Health and fitness related tasks"
      color: "#28a745"
    }
  ) {
    id
    name
    description
    color
  }
}
```

#### Create a Tag
```graphql
mutation {
  createTag(
    input: {
      name: "important"
      color: "#dc3545"
    }
  ) {
    id
    name
    color
  }
}
```

#### Delete a Todo
```graphql
mutation {
  deleteTodo(id: 1)
}
```

## Sample Data

The application comes with pre-seeded data:

**Categories:**
- Work (Blue)
- Personal (Green)  
- Shopping (Yellow)

**Tags:**
- urgent (Red)
- meeting (Purple)
- home (Orange)

**Todos:**
- Complete project documentation (Work, High Priority)
- Buy groceries (Shopping, Medium Priority)
- Schedule dentist appointment (Personal, Low Priority, Completed)

## Technical Details

- **Framework**: ASP.NET Core 10
- **GraphQL Server**: Hot Chocolate 15.1.10
- **Database**: Entity Framework Core with In-Memory Database
- **Features**: CORS enabled, filtering, sorting, pagination
- **Architecture**: Clean separation with Models, Data, and GraphQL layers

## API Endpoints

- **GraphQL Endpoint**: `/graphql`
- **GraphQL IDE**: `/graphql` (Development only)

## Development

The API supports:
- Real-time GraphQL schema introspection
- Built-in GraphQL IDE (Banana Cake Pop) in development mode
- Comprehensive error handling
- Input validation
- CORS support for frontend integration

## Future Enhancements

Potential improvements could include:
- User authentication and authorization
- Real database support (SQL Server, PostgreSQL)
- Subscriptions for real-time updates
- File upload support
- Advanced search capabilities
- Audit logging
