using Ecom.Models;

namespace Ecom.Data
{
    /// <summary>
    /// Seeds the database with initial data
    /// </summary>
    public static class DbSeeder
    {
        /// <summary>
        /// Seeds the database with sample data
        /// </summary>
        public static void Seed(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if data already exists
            if (context.Users.Any() || context.Products.Any())
            {
                return; // Database has been seeded
            }

            // Seed Users
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@example.com",
                Password = "admin123", // In production, this should be hashed
                FirstName = "Admin",
                LastName = "User",
                IsAdmin = true
            };

            var customerUser = new User
            {
                Username = "customer",
                Email = "customer@example.com",
                Password = "customer123", // In production, this should be hashed
                FirstName = "John",
                LastName = "Doe",
                IsAdmin = false
            };

            context.Users.AddRange(adminUser, customerUser);

            // Seed Products
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Laptop Computer",
                    Price = 999.99m,
                    Description = "High-performance laptop with 16GB RAM, 512GB SSD, and Intel i7 processor. Perfect for work and gaming.",
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=500"
                },
                new Product
                {
                    Name = "Wireless Mouse",
                    Price = 29.99m,
                    Description = "Ergonomic wireless mouse with precision tracking and long battery life. Compatible with all operating systems.",
                    ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?w=500"
                },
                new Product
                {
                    Name = "Mechanical Keyboard",
                    Price = 89.99m,
                    Description = "RGB backlit mechanical keyboard with Cherry MX switches. Perfect for typing and gaming enthusiasts.",
                    ImageUrl = "https://images.unsplash.com/photo-1541140532154-b024d705b90a?w=500"
                },
                new Product
                {
                    Name = "Monitor 27 inch",
                    Price = 299.99m,
                    Description = "4K UHD 27-inch monitor with HDR support. Excellent color accuracy and viewing angles.",
                    ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=500"
                },
                new Product
                {
                    Name = "USB-C Hub",
                    Price = 49.99m,
                    Description = "Multi-port USB-C hub with HDMI, USB 3.0, and SD card reader. Expand your connectivity options.",
                    ImageUrl = "https://images.unsplash.com/photo-1587825140708-dfaf72ae4b04?w=500"
                },
                new Product
                {
                    Name = "Webcam HD",
                    Price = 79.99m,
                    Description = "1080p HD webcam with auto-focus and noise-canceling microphone. Perfect for video calls and streaming.",
                    ImageUrl = "https://images.unsplash.com/photo-1587825140708-dfaf72ae4b04?w=500"
                },
                new Product
                {
                    Name = "Desk Chair",
                    Price = 199.99m,
                    Description = "Ergonomic office chair with lumbar support and adjustable height. Comfortable for long work sessions.",
                    ImageUrl = "https://images.unsplash.com/photo-1506439773649-6e0eb8cfb237?w=500"
                },
                new Product
                {
                    Name = "Desk Lamp",
                    Price = 39.99m,
                    Description = "LED desk lamp with adjustable brightness and color temperature. Eye-friendly lighting for your workspace.",
                    ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=500"
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
