# Product Demo App

A simple ASP.NET Core MVC application demonstrating CRUD operations with PostgreSQL database using Entity Framework Core.

## Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 9.0 SDK** or later
  - Download from: https://dotnet.microsoft.com/download
  - Verify installation: `dotnet --version`

- **PostgreSQL Database**
  - Download from: https://www.postgresql.org/download/
  - Make sure PostgreSQL service is running
  - Remember your PostgreSQL username and password

- **Git** (to clone the repository)
  - Download from: https://git-scm.com/

## Getting Started

### 1. Clone the Repository

```bash
git clone <your-repository-url>
cd ProductDemoApp
```

### 2. Configure Database Connection

Open `appsettings.json` and update the connection string with your PostgreSQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ProductDemoDB;Username=postgres;Password=YOUR_PASSWORD_HERE"
  }
}
```

**Replace:**
- `localhost` - with your PostgreSQL server address (if different)
- `YOUR_PASSWORD_HERE` - with your actual PostgreSQL password
- `postgres` - with your PostgreSQL username (if different)

### 3. Install Dependencies

Restore NuGet packages:

```bash
dotnet restore
```

### 4. Install Entity Framework Tools

Install the EF Core CLI tool globally (if not already installed):

```bash
dotnet tool install --global dotnet-ef
```

Verify installation:

```bash
dotnet ef --version
```

**Note:** If the command is not recognized, you may need to:
- Close and reopen your terminal/command prompt
- Or add the .NET tools path to your system PATH environment variable

### 5. Create the Database

Apply migrations to create the database and tables:

```bash
dotnet ef database update
```

This will:
- Create the `ProductDemoDB` database in PostgreSQL
- Create the `products` table with all required columns
- Apply all pending migrations

### 6. Build the Project

```bash
dotnet build
```

### 7. Run the Application

```bash
dotnet run
```

The application will start and display:
```
Now listening on: http://localhost:5254
```

### 8. Access the Application

Open your web browser and navigate to:

```
http://localhost:5254
```

You should see the Products page where you can:
- View all products
- Create new products
- Edit existing products
- View product details
- Delete products

## Project Structure

```
ProductDemoApp/
├── Controllers/
│   ├── HomeController.cs
│   └── ProductsController.cs       # Product CRUD operations
├── Data/
│   └── ApplicationDbContext.cs     # EF Core DbContext
├── Models/
│   ├── Product.cs                  # Product entity
│   └── ErrorViewModel.cs
├── Repositories/
│   └── ProductRepository.cs        # Data access layer
├── Services/
│   └── ProductService.cs           # Business logic layer
├── Views/
│   ├── Products/
│   │   ├── Index.cshtml           # List products
│   │   ├── Create.cshtml          # Add product form
│   │   ├── Edit.cshtml            # Edit product form
│   │   ├── Details.cshtml         # View product details
│   │   └── Delete.cshtml          # Delete confirmation
│   ├── Home/
│   └── Shared/
├── Migrations/                     # EF Core migrations
├── wwwroot/
│   └── css/
│       └── site.css               # Custom styles
├── appsettings.json               # Configuration
├── Program.cs                     # Application entry point
└── ProductDemoApp.csproj          # Project file
```

## Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 9.0)
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core 9.0
- **Database Provider**: Npgsql.EntityFrameworkCore.PostgreSQL 9.0.4
- **Web Server**: Kestrel (built-in)
- **Architecture**: Repository + Service Layer Pattern

## Features

- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Clean architecture with layers (Controller → Service → Repository → Data)
- ✅ Entity Framework Core with Code-First approach
- ✅ PostgreSQL database integration
- ✅ Data validation using Data Annotations
- ✅ Responsive UI with Bootstrap
- ✅ Multi-language support (via LanguageCode field)

## Common Issues and Solutions

### Issue: `dotnet ef` command not found

**Solution:**
1. Install the tool: `dotnet tool install --global dotnet-ef`
2. Close and reopen your terminal
3. Or refresh PATH: 
   ```powershell
   # PowerShell
   $env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
   ```

### Issue: Database connection error

**Solution:**
1. Verify PostgreSQL is running
2. Check your connection string in `appsettings.json`
3. Ensure the username and password are correct
4. Test connection using pgAdmin or psql

### Issue: Migration errors

**Solution:**
1. Drop the database: `dotnet ef database drop`
2. Remove all migration files from the `Migrations` folder
3. Create new migration: `dotnet ef migrations add InitialCreate`
4. Update database: `dotnet ef database update`

### Issue: Port already in use

**Solution:**
Edit `Properties/launchSettings.json` and change the port number in the `applicationUrl` field.

## Database Schema

### Products Table

| Column | Type | Constraints |
|--------|------|------------|
| Id | integer | Primary Key, Auto-increment |
| Name | varchar(100) | NOT NULL |
| Description | varchar(500) | NOT NULL |
| Price | numeric | NOT NULL, Range(0-1000000) |
| LanguageCode | varchar(5) | NOT NULL |

## Useful Commands

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Create a new migration
dotnet ef migrations add <MigrationName>

# Apply migrations to database
dotnet ef database update

# Rollback to a specific migration
dotnet ef database update <MigrationName>

# Remove last migration
dotnet ef migrations remove

# List all migrations
dotnet ef migrations list

# Drop the database
dotnet ef database drop

# View Entity Framework help
dotnet ef --help
```

## Development Workflow

1. Make changes to your models/entities
2. Create migration: `dotnet ef migrations add DescriptiveName`
3. Review the generated migration files
4. Apply migration: `dotnet ef database update`
5. Test your changes
6. Commit to Git

## Testing the Application

1. **Create a Product:**
   - Navigate to http://localhost:5254
   - Click "Add New Product"
   - Fill in the form and submit

2. **View Products:**
   - See all products in the list
   - Click "Details" to view a product

3. **Edit a Product:**
   - Click "Edit" on any product
   - Modify fields and save

4. **Delete a Product:**
   - Click "Delete" on any product
   - Confirm deletion

## Contributing

Feel free to fork this project and submit pull requests!

## License

This project is for educational purposes.

## Support

If you encounter any issues:
1. Check the "Common Issues and Solutions" section above
2. Verify all prerequisites are installed
3. Ensure PostgreSQL is running
4. Check the application logs in the terminal

---

**Happy Coding!** 🚀
