# Sample GraphQL Queries for Todo API

## Basic Queries

### Get All Todos
```graphql
query GetAllTodos {
  todos {
    id
    title
    description
    isCompleted
    priority
    createdAt
    completedAt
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
```

### Get Todos with Pagination
```graphql
query GetTodosPaginated {
  todos(first: 5) {
    nodes {
      id
      title
      isCompleted
      priority
    }
    pageInfo {
      hasNextPage
      hasPreviousPage
      startCursor
      endCursor
    }
  }
}
```

### Get Todos with Filtering
```graphql
query GetFilteredTodos {
  todos(where: { 
    isCompleted: { eq: false }
    priority: { eq: HIGH }
  }) {
    id
    title
    priority
    category {
      name
    }
  }
}
```

### Get Todos with Sorting
```graphql
query GetSortedTodos {
  todos(order: { createdAt: DESC }) {
    id
    title
    createdAt
    priority
  }
}
```

### Get Todo by ID
```graphql
query GetTodoById {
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

### Get All Categories
```graphql
query GetAllCategories {
  categories {
    id
    name
    description
    color
    createdAt
    todos {
      id
      title
      isCompleted
    }
  }
}
```

### Get All Tags
```graphql
query GetAllTags {
  tags {
    id
    name
    color
    createdAt
    todos {
      id
      title
    }
  }
}
```

### Get Todo Statistics
```graphql
query GetTodoStatistics {
  todoStatistics {
    total
    completed
    pending
    highPriority
  }
}
```

### Get Todos by Filter (Custom)
```graphql
query GetTodosByCustomFilter {
  todosByFilter(filter: {
    isCompleted: false
    priority: HIGH
    createdAfter: "2024-01-01T00:00:00Z"
    tagIds: [1]
  }) {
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

## Mutation Examples

### Create Todo
```graphql
mutation CreateTodo {
  createTodo(input: {
    title: "Learn GraphQL"
    description: "Complete the GraphQL tutorial and build a sample API"
    priority: MEDIUM
    categoryId: 1
    tagIds: [1, 2]
  }) {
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

### Update Todo
```graphql
mutation UpdateTodo {
  updateTodo(input: {
    id: 1
    title: "Updated: Complete project documentation"
    isCompleted: true
    priority: LOW
  }) {
    id
    title
    isCompleted
    completedAt
    priority
  }
}
```

### Toggle Todo Completion
```graphql
mutation ToggleTodo {
  toggleTodoCompletion(id: 2) {
    id
    title
    isCompleted
    completedAt
  }
}
```

### Delete Todo
```graphql
mutation DeleteTodo {
  deleteTodo(id: 3)
}
```

### Create Category
```graphql
mutation CreateCategory {
  createCategory(input: {
    name: "Health & Fitness"
    description: "Health, fitness, and wellness related tasks"
    color: "#28a745"
  }) {
    id
    name
    description
    color
    createdAt
  }
}
```

### Update Category
```graphql
mutation UpdateCategory {
  updateCategory(input: {
    id: 1
    name: "Work & Career"
    description: "Professional and career development tasks"
    color: "#007bff"
  }) {
    id
    name
    description
    color
  }
}
```

### Create Tag
```graphql
mutation CreateTag {
  createTag(input: {
    name: "priority"
    color: "#ffc107"
  }) {
    id
    name
    color
    createdAt
  }
}
```

### Update Tag
```graphql
mutation UpdateTag {
  updateTag(input: {
    id: 1
    name: "super-urgent"
    color: "#dc3545"
  }) {
    id
    name
    color
  }
}
```

## Complex Queries

### Get Complete Todo Data Structure
```graphql
query GetCompleteTodoStructure {
  todos {
    id
    title
    description
    isCompleted
    priority
    createdAt
    completedAt
    category {
      id
      name
      description
      color
      todos {
        id
        title
        isCompleted
      }
    }
    tags {
      id
      name
      color
      todos {
        id
        title
      }
    }
  }
}
```

### Get Dashboard Data
```graphql
query GetDashboardData {
  todoStatistics {
    total
    completed
    pending
    highPriority
  }
  
  categories {
    id
    name
    color
    todos {
      id
      isCompleted
    }
  }
  
  recentTodos: todos(
    first: 5
    order: { createdAt: DESC }
  ) {
    nodes {
      id
      title
      priority
      createdAt
    }
  }
}
```

### Search and Filter Combined
```graphql
query SearchTodos {
  todos(
    first: 10
    where: {
      and: [
        { isCompleted: { eq: false } }
        { 
          or: [
            { priority: { eq: HIGH } }
            { priority: { eq: CRITICAL } }
          ]
        }
      ]
    }
    order: { priority: DESC }
  ) {
    nodes {
      id
      title
      priority
      category {
        name
      }
      tags {
        name
      }
    }
    pageInfo {
      hasNextPage
    }
  }
}
```
