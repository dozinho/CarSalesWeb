using CarSales.Data;
using CarSales.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarSales.Services
{
    public class UserRoleService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UserRoleService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<UserRole> GetUserRoleAsync(ApplicationUser? user)
        {
            if (user == null) return UserRole.User;
            return user.Role;
        }

        public async Task<bool> IsAdminAsync(ApplicationUser? user)
        {
            if (user == null) return false;
            return user.Role == UserRole.Admin;
        }

        public async Task<bool> IsUserAsync(ApplicationUser? user)
        {
            if (user == null) return false;
            return user.Role == UserRole.User;
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            // Admin page should show all users including inactive ones
            return await _context.Users
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<List<ApplicationUser>> SearchUsersAsync(string? searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return await GetAllUsersAsync();

            var searchLower = searchText.ToLower();
            // Admin page should show all users including inactive ones
            return await _context.Users
                .Where(u => u.UserName!.ToLower().Contains(searchLower) ||
                     (u.DisplayName != null && u.DisplayName.ToLower().Contains(searchLower)) ||
                     (u.Email != null && u.Email.ToLower().Contains(searchLower)))
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<int> BulkDeleteUsersAsync(List<string> userIds, bool softDelete = false)
        {
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            if (softDelete)
            {
                foreach (var user in users)
                {
                    user.IsActive = false;
                }
            }
            else
            {
                _context.Users.RemoveRange(users);
            }

            return await _context.SaveChangesAsync();
        }

        public async Task<int> BulkActivateUsersAsync(List<string> userIds)
        {
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            foreach (var user in users)
            {
                user.IsActive = true;
            }

            return await _context.SaveChangesAsync();
        }
    }
}


