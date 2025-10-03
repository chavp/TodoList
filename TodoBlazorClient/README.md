# Todo Blazor Client

A modern, responsive Todo application built with Blazor WebAssembly that consumes the Todo GraphQL API.

## Features

### 🎯 **Core Functionality**
- **Dashboard** with statistics and recent todos
- **Complete Todo Management** (Create, Read, Update, Delete)
- **Category Organization** with color-coded visual indicators
- **Tag System** for flexible todo labeling
- **Priority Levels** (Low, Medium, High, Critical) with visual indicators
- **Completion Tracking** with timestamps

### 🎨 **User Experience**
- **Responsive Design** that works on desktop and mobile
- **Modern UI** with Bootstrap 5 and FontAwesome icons
- **Interactive Components** with hover effects and animations
- **Real-time Updates** with instant feedback
- **Form Validation** with user-friendly error messages
- **Loading States** with spinners and progress indicators

### 🔧 **Technical Features**
- **Blazor WebAssembly** for client-side rendering
- **GraphQL Integration** with custom HTTP client
- **Component-based Architecture** for maintainability
- **Custom CSS** with modern design system
- **Error Handling** with user-friendly messages
- **Async Operations** for smooth user experience

## Getting Started

### Prerequisites
- .NET 10 SDK (Preview)
- Todo GraphQL API running on `http://localhost:5056`

### Running the Application

1. Navigate to the project directory:
   ```bash
   cd TodoBlazorClient
   ```

2. Start the development server:
   ```bash
   dotnet run
   ```

3. Open your browser to: `http://localhost:5000` (or the port shown in console)

### Building for Production

```bash
dotnet publish -c Release
```

## Project Structure

```
TodoBlazorClient/
├── Models/                     # Data models
│   └── Todo.cs                # Todo, Category, Tag models and DTOs
├── Services/                   # Business logic
│   └── GraphQLService.cs      # GraphQL API client
├── Pages/                      # Application pages
│   ├── Home.razor             # Dashboard with statistics
│   ├── Todos.razor            # Todo management
│   ├── Categories.razor       # Category management
│   └── Tags.razor             # Tag management
├── Layout/                     # Layout components
│   └── MainLayout.razor       # Main application layout
├── wwwroot/                    # Static assets
│   ├── css/app.css           # Custom styles
│   └── index.html            # Main HTML template
└── Program.cs                  # Application entry point
```

## Pages Overview

### 🏠 **Dashboard (Home)**
- **Statistics Cards**: Total, Completed, Pending, High Priority todos
- **Recent Todos**: Latest 5 todos with quick completion toggle
- **Progress Visualization**: Completion rate and priority distribution
- **Quick Actions**: Refresh data, navigate to todo management

### 📝 **Todos Page**
- **Advanced Filtering**: By status, priority, category, and search text
- **Todo Cards**: Visual cards with priority indicators and category colors
- **Inline Actions**: Complete, edit, delete todos directly from cards
- **Create/Edit Modal**: Full-featured form with validation
- **Responsive Grid**: Adapts to different screen sizes

### 📁 **Categories Page**
- **Category Cards**: Display with color indicators and todo counts
- **Color Picker**: Visual color selection for easy identification
- **Usage Statistics**: Shows how many todos use each category
- **CRUD Operations**: Create, edit, and delete categories

### 🏷️ **Tags Page**
- **Tag Pills**: Visual representation with custom colors
- **Live Preview**: See tag appearance while creating/editing
- **Usage Tracking**: Display todo count for each tag
- **Compact Layout**: Efficient use of space for tag management

## GraphQL Integration

The application uses a custom GraphQL client that communicates with the backend API:

### **Queries Supported:**
- `getTodos` - Fetch todos with filtering and pagination
- `getTodoById` - Get specific todo with relations
- `getCategories` - Fetch all categories
- `getTags` - Fetch all tags
- `getTodoStatistics` - Get dashboard statistics

### **Mutations Supported:**
- `createTodo` - Create new todo
- `updateTodo` - Update existing todo
- `toggleTodoCompletion` - Toggle completion status
- `deleteTodo` - Delete todo
- `createCategory` - Create new category
- `createTag` - Create new tag

## Styling and Design

### **Design System**
- **Primary Color**: `#007bff` (Bootstrap Blue)
- **Success Color**: `#28a745` (Green for completed items)
- **Warning Color**: `#ffc107` (Yellow for medium priority)
- **Danger Color**: `#dc3545` (Red for high/critical priority)

### **Priority Indicators**
- **Low**: Green left border and badge
- **Medium**: Yellow left border and badge
- **High**: Red left border and badge
- **Critical**: Animated red gradient border and badge

### **Responsive Breakpoints**
- **Mobile**: < 768px (single column layout)
- **Tablet**: 768px - 1024px (2-column layout)
- **Desktop**: > 1024px (3-4 column layout)

## Form Validation

All forms include comprehensive validation:
- **Required Fields**: Title fields are mandatory
- **Length Limits**: Enforced on all text inputs
- **Format Validation**: Color hex codes, etc.
- **Real-time Feedback**: Instant validation messages
- **Submit Prevention**: Disabled submit buttons during validation errors

## Error Handling

The application provides robust error handling:
- **Network Errors**: Connection issues with the API
- **GraphQL Errors**: Server-side validation and logic errors
- **Client Errors**: Form validation and user input errors
- **Loading States**: Visual feedback during async operations
- **Retry Mechanisms**: Refresh buttons to retry failed operations

## Performance Features

- **Lazy Loading**: Components load on demand
- **Efficient Rendering**: Minimal re-renders with proper state management
- **Caching**: Service responses cached where appropriate
- **Optimized Builds**: Production builds are minified and compressed
- **Progressive Enhancement**: Works without JavaScript for basic functionality

## Browser Support

- **Modern Browsers**: Chrome 88+, Firefox 78+, Safari 14+, Edge 88+
- **WebAssembly**: Required for Blazor functionality
- **ES2018**: Modern JavaScript features used
- **Responsive**: Works on mobile browsers

## Development

### **Adding New Features**
1. Create models in `Models/` directory
2. Add service methods in `GraphQLService.cs`
3. Create page components in `Pages/`
4. Update navigation in `MainLayout.razor`
5. Add custom styles in `wwwroot/css/app.css`

### **Best Practices**
- Use async/await for all API calls
- Implement proper error handling
- Add loading states for better UX
- Follow Blazor component lifecycle
- Use data annotations for validation
- Keep components focused and reusable

## API Dependencies

This client requires the Todo GraphQL API to be running with the following endpoints:
- **GraphQL Endpoint**: `http://localhost:5056/graphql`
- **Schema**: Must support queries and mutations as defined in `GraphQLService.cs`

## Future Enhancements

Potential improvements could include:
- **Real-time Updates**: SignalR integration for live updates
- **Offline Support**: PWA functionality with service workers
- **Drag & Drop**: Reorder todos and change priorities
- **Dark Mode**: Theme switching capability
- **Export/Import**: Todo data backup and restore
- **Advanced Search**: Full-text search with highlighting
- **Keyboard Shortcuts**: Power user keyboard navigation
- **Accessibility**: Enhanced ARIA labels and keyboard navigation

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is part of the Todo GraphQL API demonstration and is provided as-is for educational purposes.