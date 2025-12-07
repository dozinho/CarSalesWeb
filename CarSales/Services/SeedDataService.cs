using CarSales.Data;
using CarSales.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarSales.Services
{
    public class SeedDataService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SeedDataService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
            // Note: Database migrations should be applied before calling this method
            // Seed roles if they don't exist
            
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }

            // Seed admin user
            var adminUser = await _userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@carsales.com",
                    EmailConfirmed = true,
                    Role = UserRole.Admin,
                    DisplayName = "Administrator",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await _userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else if (adminUser.Role != UserRole.Admin)
            {
                adminUser.Role = UserRole.Admin;
                await _userManager.UpdateAsync(adminUser);
            }

            // Seed regular user
            var regularUser = await _userManager.FindByNameAsync("john");
            if (regularUser == null)
            {
                regularUser = new ApplicationUser
                {
                    UserName = "john",
                    Email = "john@carsales.com",
                    EmailConfirmed = true,
                    Role = UserRole.User,
                    DisplayName = "John Smith",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await _userManager.CreateAsync(regularUser, "User123!");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(regularUser, "User");
                }
            }

            // Seed cars if none exist
            if (!await _context.Cars.AnyAsync())
            {
                var cars = new List<Car>
                {
                    new Car
                    {
                        Make = "Toyota",
                        Model = "Camry",
                        Year = 2022,
                        Price = 25000,
                        Color = "Silver",
                        ImageName = "car_camry.png",
                        Description = "Reliable and fuel-efficient sedan perfect for daily commuting.",
                        Mileage = "15,000 miles",
                        FuelType = "Gasoline",
                        Transmission = "Automatic",
                        SellerPhone = "+1234567890",
                        SellerEmail = "toyota.camry@dealer.com",
                        CreatedBy = "System",
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    },
                    new Car
                    {
                        Make = "Honda",
                        Model = "Civic",
                        Year = 2021,
                        Price = 22000,
                        Color = "Blue",
                        ImageName = "car_civic.png",
                        Description = "Sporty and efficient compact car with excellent resale value.",
                        Mileage = "18,500 miles",
                        FuelType = "Gasoline",
                        Transmission = "CVT",
                        SellerPhone = "+1234567891",
                        SellerEmail = "honda.civic@dealer.com",
                        CreatedBy = "System",
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    },
                    new Car
                    {
                        Make = "Ford",
                        Model = "F-150",
                        Year = 2023,
                        Price = 35000,
                        Color = "Red",
                        ImageName = "car_f150.png",
                        Description = "Powerful pickup truck perfect for work and recreation.",
                        Mileage = "8,000 miles",
                        FuelType = "Gasoline",
                        Transmission = "Automatic",
                        SellerPhone = "+1234567892",
                        SellerEmail = "ford.f150@dealer.com",
                        CreatedBy = "System",
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    },
                    new Car
                    {
                        Make = "BMW",
                        Model = "X5",
                        Year = 2022,
                        Price = 55000,
                        Color = "Black",
                        ImageName = "car_x5.png",
                        Description = "Luxury SUV with premium features and excellent performance.",
                        Mileage = "12,000 miles",
                        FuelType = "Gasoline",
                        Transmission = "Automatic",
                        SellerPhone = "+1234567893",
                        SellerEmail = "bmw.x5@dealer.com",
                        CreatedBy = "System",
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    },
                    new Car
                    {
                        Make = "Tesla",
                        Model = "Model 3",
                        Year = 2023,
                        Price = 45000,
                        Color = "White",
                        ImageName = "car_model3.png",
                        Description = "Electric vehicle with cutting-edge technology and zero emissions.",
                        Mileage = "5,000 miles",
                        FuelType = "Electric",
                        Transmission = "Automatic",
                        SellerPhone = "+1234567894",
                        SellerEmail = "tesla.model3@dealer.com",
                        CreatedBy = "System",
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    }
                };

                _context.Cars.AddRange(cars);
                await _context.SaveChangesAsync();
            }
        }
    }
}

