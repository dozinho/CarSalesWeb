using CarSales.Data;
using CarSales.Models;
using Microsoft.EntityFrameworkCore;

namespace CarSales.Services
{
    public class CarService
    {
        private readonly ApplicationDbContext _context;

        public CarService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Car>> GetAllCarsAsync()
        {
            return await _context.Cars
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<Car?> GetCarByIdAsync(int id)
        {
            return await _context.Cars
                .Where(c => c.Id == id && c.IsActive)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddCarAsync(Car car, string? userId = null)
        {
            car.CreatedBy = userId ?? "Unknown";
            car.ApplicationUserId = userId;
            car.CreatedDate = DateTime.Now;
            car.IsActive = true;

            _context.Cars.Add(car);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateCarAsync(Car car)
        {
            car.UpdatedDate = DateTime.Now;
            _context.Cars.Update(car);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteCarAsync(int id)
        {
            // Soft delete: Find car regardless of IsActive status for deletion
            var car = await _context.Cars
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            
            if (car != null)
            {
                car.IsActive = false;
                car.UpdatedDate = DateTime.Now;
                _context.Cars.Update(car);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> HardDeleteCarAsync(int id)
        {
            // Hard delete: Permanently remove from database
            var car = await _context.Cars
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            
            if (car != null)
            {
                _context.Cars.Remove(car);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> BulkHardDeleteCarsAsync(List<int> ids)
        {
            // Hard delete multiple cars
            var cars = await _context.Cars
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();
            
            if (cars.Any())
            {
                _context.Cars.RemoveRange(cars);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> RestoreCarAsync(int id)
        {
            // Restore a soft-deleted car
            var car = await _context.Cars
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
            
            if (car != null)
            {
                car.IsActive = true;
                car.UpdatedDate = DateTime.Now;
                _context.Cars.Update(car);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> BulkRestoreCarsAsync(List<int> ids)
        {
            // Restore multiple soft-deleted cars
            var cars = await _context.Cars
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();
            
            if (cars.Any())
            {
                foreach (var car in cars)
                {
                    car.IsActive = true;
                    car.UpdatedDate = DateTime.Now;
                }
                _context.Cars.UpdateRange(cars);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> GetTotalCarsCountAsync(bool includeInactive = false)
        {
            if (includeInactive)
                return await _context.Cars.CountAsync();
            return await _context.Cars.Where(c => c.IsActive).CountAsync();
        }

        public async Task<List<Car>> GetAllCarsForAdminAsync()
        {
            // Admin can see all cars including inactive ones
            return await _context.Cars
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Car>> SearchCarsAsync(string? searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return await GetAllCarsAsync();

            var searchLower = searchText.ToLower();
            return await _context.Cars
                .Where(c => c.IsActive &&
                    (c.Make.ToLower().Contains(searchLower) ||
                     c.Model.ToLower().Contains(searchLower) ||
                     c.Year.ToString().Contains(searchText)))
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Car>> FilterCarsAsync(string? filter, string? searchText = null)
        {
            var query = _context.Cars.Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var searchLower = searchText.ToLower();
                query = query.Where(c =>
                    c.Make.ToLower().Contains(searchLower) ||
                    c.Model.ToLower().Contains(searchLower) ||
                    c.Year.ToString().Contains(searchText));
            }

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query = filter switch
                {
                    "Under $30K" => query.Where(c => c.Price < 30000),
                    "2022+" => query.Where(c => c.Year >= 2022),
                    "Luxury" => query.Where(c => c.Make == "BMW" || c.Make == "Tesla" || c.Price > 40000),
                    "Electric" => query.Where(c => c.FuelType == "Electric"),
                    "Gasoline" => query.Where(c => c.FuelType == "Gasoline"),
                    _ => query
                };
            }

            return await query.OrderByDescending(c => c.CreatedDate).ToListAsync();
        }


        public async Task<decimal> GetAveragePriceAsync()
        {
            var cars = await _context.Cars.Where(c => c.IsActive).ToListAsync();
            return cars.Any() ? cars.Average(c => c.Price) : 0;
        }

        public async Task<List<string>> GetUniqueMakesAsync()
        {
            return await _context.Cars
                .Where(c => c.IsActive)
                .Select(c => c.Make)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
        }
    }
}


