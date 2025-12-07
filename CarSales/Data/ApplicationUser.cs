using Microsoft.AspNetCore.Identity;
using CarSales.Models;

namespace CarSales.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public UserRole Role { get; set; } = UserRole.User;
        public string? DisplayName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
