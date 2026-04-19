using Microsoft.AspNetCore.Identity;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Seed Roles
            string[] roles = { "Admin", "Waiter", "Cashier" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@rms.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Waiter User
            var waiterEmail = "waiter@rms.com";
            var waiterUser = await userManager.FindByEmailAsync(waiterEmail);
            if (waiterUser == null)
            {
                waiterUser = new ApplicationUser
                {
                    UserName = waiterEmail,
                    Email = waiterEmail,
                    FullName = "John Waiter",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(waiterUser, "Waiter@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(waiterUser, "Waiter");
                }
            }

            // Seed Cashier User
            var cashierEmail = "cashier@rms.com";
            var cashierUser = await userManager.FindByEmailAsync(cashierEmail);
            if (cashierUser == null)
            {
                cashierUser = new ApplicationUser
                {
                    UserName = cashierEmail,
                    Email = cashierEmail,
                    FullName = "Jane Cashier",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(cashierUser, "Cashier@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(cashierUser, "Cashier");
                }
            }

            // Seed Tables
            if (!context.Tables.Any())
            {
                var tables = new List<Table>
                {
                    new Table { TableNumber = 1, Capacity = 2, Location = "Indoor", Status = TableStatus.Available },
                    new Table { TableNumber = 2, Capacity = 2, Location = "Indoor", Status = TableStatus.Available },
                    new Table { TableNumber = 3, Capacity = 4, Location = "Indoor", Status = TableStatus.Available },
                    new Table { TableNumber = 4, Capacity = 4, Location = "Indoor", Status = TableStatus.Available },
                    new Table { TableNumber = 5, Capacity = 6, Location = "Indoor", Status = TableStatus.Available },
                    new Table { TableNumber = 6, Capacity = 6, Location = "Outdoor", Status = TableStatus.Available },
                    new Table { TableNumber = 7, Capacity = 4, Location = "Outdoor", Status = TableStatus.Available },
                    new Table { TableNumber = 8, Capacity = 8, Location = "Private", Status = TableStatus.Available },
                    new Table { TableNumber = 9, Capacity = 10, Location = "Private", Status = TableStatus.Available },
                    new Table { TableNumber = 10, Capacity = 2, Location = "Outdoor", Status = TableStatus.Available },
                };
                context.Tables.AddRange(tables);
            }

            // Seed sample Menu Items
            if (!context.MenuItems.Any())
            {
                var menuItems = new List<MenuItem>
                {
                    new MenuItem { FoodName = "Chicken Biryani", Category = "Main Course", Price = 350, QuantityAvailable = 50, Status = MenuItemStatus.Available, ImageUrl = "/images/biryani.jpg", Description = "Aromatic basmati rice with tender chicken pieces", LowStockThreshold = 10 },
                    new MenuItem { FoodName = "Butter Chicken", Category = "Main Course", Price = 400, QuantityAvailable = 40, Status = MenuItemStatus.Available, ImageUrl = "/images/butterchicken.jpg", Description = "Creamy tomato-based chicken curry", LowStockThreshold = 10 },
                    new MenuItem { FoodName = "Paneer Tikka", Category = "Starters", Price = 250, QuantityAvailable = 30, Status = MenuItemStatus.Available, ImageUrl = "/images/paneertikka.jpg", Description = "Grilled cottage cheese with spices", LowStockThreshold = 8 },
                    new MenuItem { FoodName = "Garlic Naan", Category = "Breads", Price = 60, QuantityAvailable = 100, Status = MenuItemStatus.Available, ImageUrl = "/images/naan.jpg", Description = "Soft bread with garlic topping", LowStockThreshold = 15 },
                    new MenuItem { FoodName = "Mango Lassi", Category = "Beverages", Price = 120, QuantityAvailable = 60, Status = MenuItemStatus.Available, ImageUrl = "/images/lassi.jpg", Description = "Sweet yogurt drink with mango", LowStockThreshold = 10 },
                    new MenuItem { FoodName = "Gulab Jamun", Category = "Desserts", Price = 150, QuantityAvailable = 45, Status = MenuItemStatus.Available, ImageUrl = "/images/gulabjamun.jpg", Description = "Deep-fried milk dumplings in sugar syrup", LowStockThreshold = 10 },
                    new MenuItem { FoodName = "Veg Fried Rice", Category = "Main Course", Price = 200, QuantityAvailable = 35, Status = MenuItemStatus.Available, ImageUrl = "/images/friedrice.jpg", Description = "Stir-fried rice with mixed vegetables", LowStockThreshold = 8 },
                    new MenuItem { FoodName = "Tandoori Chicken", Category = "Starters", Price = 320, QuantityAvailable = 25, Status = MenuItemStatus.Available, ImageUrl = "/images/tandoori.jpg", Description = "Clay oven roasted chicken with spice rub", LowStockThreshold = 8 },
                    new MenuItem { FoodName = "Masala Chai", Category = "Beverages", Price = 50, QuantityAvailable = 80, Status = MenuItemStatus.Available, ImageUrl = "/images/chai.jpg", Description = "Indian-style spiced tea", LowStockThreshold = 15 },
                    new MenuItem { FoodName = "Fish Curry", Category = "Main Course", Price = 450, QuantityAvailable = 20, Status = MenuItemStatus.Available, ImageUrl = "/images/fishcurry.jpg", Description = "Fresh fish cooked in spicy coconut gravy", LowStockThreshold = 5 }
                };
                context.MenuItems.AddRange(menuItems);
            }

            // Seed sample Customers
            if (!context.Customers.Any())
            {
                var customers = new List<Customer>
                {
                    new Customer { CustomerName = "Rahul Sharma", Phone = "9876543210", Email = "rahul@email.com", CreatedAt = DateTime.Now },
                    new Customer { CustomerName = "Priya Patel", Phone = "9876543211", Email = "priya@email.com", CreatedAt = DateTime.Now },
                    new Customer { CustomerName = "Amit Singh", Phone = "9876543212", Email = "amit@email.com", CreatedAt = DateTime.Now },
                    new Customer { CustomerName = "Neha Gupta", Phone = "9876543213", Email = "neha@email.com", CreatedAt = DateTime.Now },
                    new Customer { CustomerName = "Vikram Reddy", Phone = "9876543214", Email = "vikram@email.com", CreatedAt = DateTime.Now }
                };
                context.Customers.AddRange(customers);
            }

            await context.SaveChangesAsync();
        }
    }
}
