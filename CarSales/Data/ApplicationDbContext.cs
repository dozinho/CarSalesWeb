using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CarSales.Models;

namespace CarSales.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Car entity
            builder.Entity<Car>(entity =>
            {
                entity.HasIndex(e => e.Make);
                entity.HasIndex(e => e.Model);
                entity.HasIndex(e => e.Year);
                entity.HasIndex(e => e.Price);
                entity.HasIndex(e => e.IsActive);

                entity.HasOne(e => e.ApplicationUser)
                    .WithMany()
                    .HasForeignKey(e => e.ApplicationUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
