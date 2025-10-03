# TodoFlow - Modern Todo Management System

A full-stack Todo management application featuring a **GraphQL API** backend and a **Blazor WebAssembly** frontend with a modern Trello-inspired interface.

![TodoFlow Dashboard](app-dashboard.png)

## 🚀 Project Overview

TodoFlow is a comprehensive todo management system that combines modern web technologies to deliver a seamless user experience. The application features both traditional list views and an innovative Kanban board interface for visual task management.

### 🏗️ Architecture

- **Backend**: .NET 10 GraphQL API with Hot Chocolate
- **Frontend**: Blazor WebAssembly with responsive design
- **Database**: Entity Framework Core with In-Memory Database
- **UI Framework**: Bootstrap 5 with custom CSS and FontAwesome icons

## ✨ Key Features

### 🎯 Core Functionality
- **Complete CRUD Operations** for todos, categories, and tags
- **Priority System** with visual indicators (Low, Medium, High, Critical)
- **Category Organization** with color-coded labels
- **Tag System** for flexible todo labeling
- **Status Tracking** with completion timestamps
- **Dashboard Statistics** with real-time metrics

### 🎨 User Interface
- **Trello-inspired Kanban Board** with drag-and-drop functionality
- **Responsive Design** that works on desktop, tablet, and mobile
- **Modern UI Components** with hover effects and animations
- **Dark/Light Theme Support** with smooth transitions
- **Interactive Dashboard** with statistics and recent activity

### 🔧 Technical Features
- **GraphQL API** with comprehensive query and mutation support
- **Real-time Updates** with instant feedback
- **Form Validation** with user-friendly error messages
- **Loading States** with spinners and progress indicators
- **Error Handling** with graceful fallbacks

## 📸 Application Screenshots

### 🏠 Dashboard Overview
![Dashboard Overview](app-dashboard.png)
*Main dashboard featuring statistics cards, recent todos, and quick action buttons with a clean, modern interface.*

### 📋 Kanban Board (Trello-Style)
![Kanban Board](app-kanban.png)
*Trello-inspired Kanban board with drag-and-drop functionality, status columns (To Do, In Progress, In Review, Done), and visual priority indicators.*

### 📝 Todo Management
![Todo Management](app-todos.png)
*Comprehensive todo list view with filtering options, priority indicators, category labels, and inline actions for efficient task management.*

### 📁 Category Management
![Category Management](app-categories.png)
*Color-coded category system with visual indicators, usage statistics, and easy CRUD operations for organizing todos.*

### 🏷️ Tag Management
![Tag Management](app-tags.png)
*Flexible tagging system with custom colors, usage tracking, and streamlined management interface for todo labeling.*

### 🔌 GraphQL API Explorer
![GraphQL API](app-graphql.png)
*Built-in GraphQL IDE (Banana Cake Pop) for exploring the API schema, testing queries and mutations, and viewing real-time data.*

## ✨ Key Features Demonstrated

The screenshots above showcase the comprehensive feature set of TodoFlow:

### 📊 **Dashboard Analytics**
- **Real-time Statistics**: Total, completed, pending, and high-priority todo counts
- **Progress Visualization**: Completion rates and activity metrics
- **Recent Activity**: Latest todos with quick completion toggle
- **Quick Actions**: Direct navigation to different app sections

### 🎯 **Todo Management**
- **Advanced Filtering**: By status, priority, category, and search text
- **Priority System**: Visual indicators (Low/Green, Medium/Yellow, High/Red, Critical/Animated)
- **Inline Actions**: Complete, edit, delete directly from card views
- **Responsive Design**: Adapts to different screen sizes

### 📋 **Kanban Workflow**
- **Drag & Drop**: Move todos between status columns seamlessly
- **Status Columns**: To Do, In Progress, In Review, Done
- **Visual Cards**: Clean design with priority borders and category colors
- **Quick Creation**: "Add a card" buttons for each status

### 🎨 **Organization Tools**
- **Color-Coded Categories**: Visual organization with custom colors
- **Flexible Tags**: Multiple tags per todo with custom styling
- **Usage Statistics**: Track category and tag utilization
- **Easy Management**: Create, edit, delete categories and tags

### 🔌 **Developer Experience**
- **GraphQL API**: Comprehensive schema with queries and mutations
- **Interactive IDE**: Built-in GraphQL explorer for testing
- **Real-time Updates**: Instant feedback and data synchronization
- **Modern Architecture**: .NET 10, Blazor WebAssembly, Hot Chocolate

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK (Preview)
- Modern web browser with WebAssembly support

### Quick Start

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TodoList
   ```

2. **Start the GraphQL API**
   ```bash
   cd TodoGraphQLApi
   dotnet run
   ```
   The API will be available at: `http://localhost:5056`

3. **Start the Blazor Client** (in a new terminal)
   ```bash
   cd TodoBlazorClient
   dotnet run
   ```
   The client will be available at: `http://localhost:5293`

4. **Access the Application**
   - Dashboard: `http://localhost:5293`
   - Kanban Board: `http://localhost:5293/kanban`
   - GraphQL IDE: `http://localhost:5056/graphql`

## 📁 Project Structure

```
TodoList/
├── TodoGraphQLApi/              # GraphQL API Backend
│   ├── Data/                    # Entity Framework models and context
│   ├── GraphQL/                 # GraphQL queries, mutations, and types
│   ├── Models/                  # Domain models
│   └── Program.cs               # API startup and configuration
├── TodoBlazorClient/            # Blazor WebAssembly Frontend
│   ├── Models/                  # Shared models and DTOs
│   ├── Services/                # GraphQL client and business logic
│   ├── Pages/                   # Application pages and components
│   ├── Layout/                  # Layout components
│   └── wwwroot/                 # Static assets and custom CSS
├── screenshot.png               # Dashboard screenshot
├── kanban-screenshot.png        # Kanban board screenshot
└── README.md                    # This file
```

## 🎮 Usage Guide

### Dashboard
- View todo statistics and completion rates
- See recent todos with quick actions
- Access different views through navigation

### Kanban Board
- **Drag & Drop**: Move todos between status columns
- **Add Cards**: Use "Add a card" buttons for quick creation
- **Visual Status**: See todos organized by status (To Do, In Progress, In Review, Done)
- **Priority Indicators**: Color-coded borders and badges

### Todo Management
- **Create**: Add new todos with title, description, priority, category, and tags
- **Edit**: Update todo details inline or in modal forms
- **Complete**: Toggle completion status with timestamp tracking
- **Filter**: Search and filter by status, priority, category, or text

### Categories & Tags
- **Color Coding**: Assign custom colors for visual organization
- **Usage Tracking**: See how many todos use each category/tag
- **Management**: Create, edit, and delete categories and tags

## 🔌 GraphQL API

The backend provides a comprehensive GraphQL API with the following capabilities:

### Sample Queries
```graphql
# Get todos with filtering
query {
  todos(where: { isCompleted: { eq: false } }) {
    nodes {
      id
      title
      priority
      category { name color }
      tags { name color }
    }
  }
}

# Get dashboard statistics
query {
  todoStatistics {
    total
    completed
    pending
    highPriority
  }
}
```

### Sample Mutations
```graphql
# Create a new todo
mutation {
  createTodo(input: {
    title: "Complete project"
    priority: HIGH
    categoryId: 1
    tagIds: [1, 2]
  }) {
    id
    title
    priority
  }
}
```

## 🎨 Design System

### Color Scheme
- **Primary**: `#0079bf` (Trello Blue)
- **Success**: `#28a745` (Green)
- **Warning**: `#ffc107` (Yellow)
- **Danger**: `#dc3545` (Red)

### Priority Indicators
- **Low**: Green border and badge
- **Medium**: Yellow border and badge
- **High**: Red border and badge
- **Critical**: Animated red gradient border

## 🔮 Future Enhancements

- **User Authentication** with JWT tokens
- **Real-time Collaboration** with SignalR
- **Offline Support** with PWA capabilities
- **Advanced Search** with full-text indexing
- **File Attachments** for todos
- **Notification System** for due dates
- **Dark Mode** theme switching
- **Export/Import** functionality

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is provided as-is for educational and demonstration purposes.

## 🛠️ Technologies Used

- **.NET 10** - Latest .NET framework
- **Hot Chocolate** - GraphQL server for .NET
- **Entity Framework Core** - Object-relational mapping
- **Blazor WebAssembly** - Client-side web UI framework
- **Bootstrap 5** - CSS framework
- **FontAwesome** - Icon library
- **SortableJS** - Drag and drop functionality

---

**TodoFlow** - Making task management visual and intuitive! 🚀