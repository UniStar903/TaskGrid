# TaskGrid
task management application where users can organize tasks under projects, track progress, and add comments to tasks.

## Features

- **Project Management**: Create and manage projects
- **Task Tracking**: Organize tasks within projects with priorities, statuses, and due dates
- **Comments**: Add comments to tasks for collaboration
- **Dashboard**: Overview of projects, tasks, and statistics
- **Filtering & Sorting**: Filter tasks by status/priority, sort by various criteria
- **Pagination**: Efficient handling of large task lists

## Tech Stack

### Backend
- ASP.NET Core Web API
- Entity Framework Core with SQLite
- Auto-timestamps and data seeding
- RESTful API with proper HTTP status codes
- Global exception handling

### Frontend
- React with Hooks
- React Router for navigation
- Axios for API calls
- Tailwind CSS for styling
- Custom hooks and context for state management

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later (the project targets .NET 10.0)
- Node.js 16 or later
- npm or yarn
- Git (for cloning the repository)

### Installation

1. **Clone the repository**:
   ```bash
   git clone <repository-url>
   cd TaskGrid
   ```

2. **Set up the backend**:
   - Navigate to the backend directory:
     ```bash
     cd TaskBoard.Api
     ```
   - Restore NuGet packages (installs dependencies):
     ```bash
     dotnet restore
     ```
   - Apply database migrations (sets up the SQLite database):
     ```bash
     dotnet ef database update
     ```
   - **Note**: The project uses SQLite for the database. Migrations are included in the project. If you need custom configuration (e.g., connection strings), create an `appsettings.Development.json` file by copying from `appsettings.json` and modifying it. This file is ignored by Git for security reasons.

3. **Set up the frontend**:
   - Navigate to the frontend directory:
     ```bash
     cd ../task-board-ui
     ```
   - Install npm dependencies:
     ```bash
     npm install
     ```
   - **Note**: This installs all required libraries including React, React Router, Axios, Tailwind CSS, etc.

### Running the Application

1. **Start the backend API**:
   - From the `TaskBoard.Api` directory:
     ```bash
     dotnet run
     ```
   - The API will be available at `http://localhost:5031`.

2. **Start the frontend**:
   - From the `task-board-ui` directory:
     ```bash
     npm start
     ```
   - The React development server will start, and the app will be available at `http://localhost:3000`.

### Building for Production

1. **Backend**:
   - From the `TaskBoard.Api` directory:
     ```bash
     dotnet publish -c Release
     ```
   - This creates a publishable build in the `bin/Release/net10.0/publish` directory.

2. **Frontend**:
   - From the `task-board-ui` directory:
     ```bash
     npm run build
     ```
   - This creates an optimized production build in the `build` directory.

## Assumptions and Design Decisions

- **Database**: Uses SQLite for simplicity and ease of setup in development. For production deployments, consider migrating to a more scalable database like SQL Server, PostgreSQL, or Azure SQL Database.
- **Authentication**: Not implemented in this version; assumes a trusted environment or that authentication will be added separately.
- **CORS**: Configured in the backend to allow the frontend (running on `http://localhost:3000`) to communicate with the API.
- **Environment Configuration**: Development-specific settings (like database paths) are in `appsettings.Development.json`, which is ignored by Git. Production settings should be configured via environment variables or `appsettings.json`.
- **Frontend Build**: The frontend is built with Create React App, using Tailwind CSS for styling and Axios for API calls.
- **Backend Framework**: Built with ASP.NET Core Web API, using Entity Framework Core for ORM and data access.

## API Endpoints

### Projects
- `GET /api/projects` - List all projects
- `POST /api/projects` - Create a new project
- `GET /api/projects/{id}` - Get project details
- `PUT /api/projects/{id}` - Update a project
- `DELETE /api/projects/{id}` - Delete a project

### Tasks
- `GET /api/projects/{projectId}/tasks` - List tasks with filtering/sorting/pagination
- `POST /api/projects/{projectId}/tasks` - Create a task
- `GET /api/tasks/{id}` - Get task details
- `PUT /api/tasks/{id}` - Update a task
- `DELETE /api/tasks/{id}` - Delete a task

### Comments
- `GET /api/tasks/{taskId}/comments` - List comments
- `POST /api/tasks/{taskId}/comments` - Add a comment
- `DELETE /api/comments/{id}` - Delete a comment

### Dashboard
- `GET /api/dashboard` - Get dashboard statistics

## Database Schema

The application uses SQLite with the following entities:

- **Project**: Name, Description, CreatedAt
- **Task**: Title, Description, Priority, Status, DueDate, CreatedAt, UpdatedAt
- **Comment**: Author, Body, CreatedAt

Relationships include cascade deletes for maintaining data integrity.

## Development

### Running Tests
```bash
# Backend tests (if implemented)
dotnet test

# Frontend tests
npm test
```

### Building for Production
```bash
# Backend
dotnet publish -c Release

# Frontend
npm run build
```