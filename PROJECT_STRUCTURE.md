# Project Structure Overview

## Brief Explanation

This is a simple ASP.NET Core MVC e-commerce application following the standard MVC (Model-View-Controller) pattern. The project is organized into clear, beginner-friendly folders.

## Folder Structure

### **Controllers/**
Contains all controller classes that handle HTTP requests and business logic:
- `HomeController.cs` - Home page with featured products
- `ProductsController.cs` - Product catalog and details
- `CartController.cs` - Shopping cart operations (add, remove, update)
- `CheckoutController.cs` - Checkout process and order creation
- `OrdersController.cs` - Order history and details
- `AccountController.cs` - User registration, login, logout
- `AdminController.cs` - Product management (admin only)

### **Models/**
Contains entity classes representing database tables:
- `User.cs` - User account information
- `Product.cs` - Product catalog items
- `CartItem.cs` - Shopping cart items (session-based)
- `Order.cs` - Customer orders
- `OrderItem.cs` - Items within an order

### **Views/**
Contains Razor view files (.cshtml) for the user interface:
- `Shared/` - Layout files and partial views
- `Home/` - Home page views
- `Products/` - Product listing and details
- `Cart/` - Shopping cart view
- `Checkout/` - Checkout and confirmation pages
- `Orders/` - Order history and details
- `Account/` - Login and registration pages
- `Admin/` - Admin product management pages

### **Data/**
Contains data access layer:
- `ApplicationDbContext.cs` - Entity Framework Core database context
- `DbSeeder.cs` - Database seeding for initial data

### **Root Files**
- `Program.cs` - Application entry point and configuration
- `appsettings.json` - Configuration settings (connection strings, etc.)
- `Ecom.csproj` - Project file with dependencies
- `README.md` - Setup and usage instructions

## How It Works

1. **Request Flow**: User makes HTTP request → Controller receives it → Controller uses Models/DbContext to get data → Controller passes data to View → View renders HTML → Response sent to user

2. **Authentication**: Session-based (no JWT). User credentials stored in session after login.

3. **Shopping Cart**: Stored in session as JSON-serialized list. No database table needed.

4. **Database**: SQL Server LocalDB with Entity Framework Core. Migrations handle schema creation.

5. **Admin Access**: Simple boolean flag (`IsAdmin`) on User model. Admin users can access admin panel.

## Key Concepts

- **MVC Pattern**: Separation of concerns (Model = data, View = UI, Controller = logic)
- **Entity Framework Core**: ORM that maps C# classes to database tables
- **Razor Views**: C# code embedded in HTML for dynamic content
- **Session State**: Server-side storage for user data (cart, login status)
- **Dependency Injection**: Controllers receive DbContext through constructor

This structure makes the code easy to understand, maintain, and extend!
