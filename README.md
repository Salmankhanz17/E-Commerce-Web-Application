# E-Commerce Web Application

A simple and beginner-friendly e-commerce web application built with ASP.NET Core MVC and Entity Framework Core.

## Features

- **User Authentication**: Registration, login, and logout with session-based authentication
- **Product Catalog**: Browse products with details and images
- **Shopping Cart**: Add, remove, and update items in the cart (session-based)
- **Checkout**: Simple checkout process with shipping information
- **Order Management**: View order history and order details
- **Admin Panel**: Basic admin functionality to manage products (add, edit, delete)

## Project Structure

```
Ecom/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs    # User authentication
│   ├── AdminController.cs      # Product management (admin)
│   ├── CartController.cs       # Shopping cart operations
│   ├── CheckoutController.cs   # Checkout process
│   ├── HomeController.cs       # Home page
│   ├── OrdersController.cs     # Order history
│   └── ProductsController.cs   # Product catalog
├── Data/                # Data access layer
│   ├── ApplicationDbContext.cs  # EF Core DbContext
│   └── DbSeeder.cs             # Database seeding
├── Models/              # Entity models
│   ├── User.cs
│   ├── Product.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   └── OrderItem.cs
├── Views/               # Razor views
│   ├── Shared/          # Shared layouts and partials
│   ├── Home/
│   ├── Products/
│   ├── Cart/
│   ├── Checkout/
│   ├── Orders/
│   ├── Account/
│   └── Admin/
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration
└── Ecom.csproj         # Project file
```

## Prerequisites

- .NET 8.0 SDK or later
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or Visual Studio Code (or any code editor)

## Setup Instructions

### 1. Clone or Download the Project

Navigate to the project directory:
```bash
cd Ecom
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Update Connection String (if needed)

Open `appsettings.json` and verify the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EcomDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

If you're using a different SQL Server instance, update the connection string accordingly.

### 4. Create and Apply Database Migrations

Run the following commands to create and apply the database migration:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Note**: If you don't have the EF Core tools installed globally, you can use:
```bash
dotnet tool install --global dotnet-ef
```

### 5. Seed the Database

The database will be automatically seeded when you run the application for the first time. The seeder creates:
- **Admin User**: 
  - Username: `admin`
  - Password: `admin123`
- **Customer User**:
  - Username: `customer`
  - Password: `customer123`
- **8 Sample Products**: Various products with images and descriptions

### 6. Run the Application

```bash
dotnet run
```

Or use Visual Studio:
- Press `F5` or click the "Run" button

The application will be available at:
- `https://localhost:5001` or `http://localhost:5000`

## Usage

### As a Customer

1. **Register/Login**: Create a new account or login with existing credentials
2. **Browse Products**: View products on the home page or products page
3. **View Product Details**: Click on any product to see details
4. **Add to Cart**: Add products to your shopping cart
5. **View Cart**: Review items in your cart and update quantities
6. **Checkout**: Fill in shipping information and place an order
7. **View Orders**: Check your order history and order details

### As an Admin

1. **Login**: Use the admin credentials (username: `admin`, password: `admin123`)
2. **Access Admin Panel**: Click "Admin" in the navigation bar
3. **Manage Products**:
   - **Add Product**: Click "Add New Product" and fill in the form
   - **Edit Product**: Click "Edit" on any product
   - **Delete Product**: Click "Delete" on any product (with confirmation)

## Default Accounts

### Admin Account
- **Username**: `admin`
- **Password**: `admin123`
- **Access**: Full admin privileges (product management)

### Customer Account
- **Username**: `customer`
- **Password**: `customer123`
- **Access**: Standard customer features (shopping, orders)

## Technical Details

### Technologies Used
- **ASP.NET Core MVC 8.0**: Web framework
- **Entity Framework Core 8.0**: ORM for database operations
- **SQL Server LocalDB**: Database (can be changed to SQL Server)
- **Bootstrap 5.3**: UI framework
- **Session State**: For shopping cart storage

### Key Features Implementation
- **Session-Based Authentication**: User sessions stored in server memory
- **Shopping Cart**: Stored in session as JSON-serialized list
- **Database-First Approach**: Using EF Core migrations
- **Simple Admin System**: Role-based using `IsAdmin` flag

## Important Notes

⚠️ **Security Considerations**:
- Passwords are stored in plain text (for educational purposes only)
- In production, use password hashing (e.g., BCrypt, ASP.NET Identity)
- Implement proper authentication and authorization
- Use HTTPS in production
- Validate and sanitize all user inputs

⚠️ **Image URLs**:
- The sample products use placeholder image URLs from Unsplash
- In production, implement proper image upload and storage

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is installed
- Check the connection string in `appsettings.json`
- Verify SQL Server service is running

### Migration Issues
- Make sure EF Core tools are installed: `dotnet tool install --global dotnet-ef`
- Delete the `Migrations` folder and recreate if needed

### Session Issues
- Ensure session middleware is configured in `Program.cs`
- Check that cookies are enabled in your browser

## Future Enhancements (Optional)

- Password hashing and encryption
- Image upload functionality
- Product categories and search
- Payment gateway integration
- Email notifications
- Product reviews and ratings
- Inventory management
- Advanced admin features

## License

This project is created for educational purposes.

## Support

For issues or questions, please refer to the ASP.NET Core documentation or create an issue in the project repository.

---

**Happy Coding! 🚀**
