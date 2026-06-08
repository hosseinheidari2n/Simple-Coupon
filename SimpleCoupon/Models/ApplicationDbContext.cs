using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCoupon.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coupon>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

                e.HasIndex(c => c.Code)
                .IsUnique();
            });
        }

        public static async Task SeedData(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (!context.Coupons.Any())
            {
                var coupons = new List<Coupon>
                {
                    new Coupon
                    {
                        Code = "Winter",
                        CreationDate = DateTime.Now,
                        DiscountType = DiscountType.Percentage,
                        ExpirationDate = DateTime.Now.AddMonths(3),
                        IsActive = false,
                        MinPurchaseAmount = 500000,
                        Value = 15
                    },
                    new Coupon
                    {
                        Code = "Spring",
                        CreationDate = DateTime.Now,
                        DiscountType = DiscountType.FixedAmount,
                        ExpirationDate = DateTime.Now.AddMonths(1),
                        IsActive = true,
                        MinPurchaseAmount = 1500000,
                        Value = 200000
                    },
                    new Coupon
                    {
                        Code = "Summer",
                        CreationDate = DateTime.Now,
                        DiscountType = DiscountType.Percentage,
                        ExpirationDate = DateTime.Now.AddMonths(3),
                        IsActive = false,
                        MinPurchaseAmount = 1000000,
                        Value = 20
                    },
                    new Coupon
                    {
                        Code = "Fall",
                        CreationDate = DateTime.Now,
                        DiscountType = DiscountType.FixedAmount,
                        ExpirationDate = DateTime.Now.AddMonths(3),
                        IsActive = false,
                        MinPurchaseAmount = 800000,
                        Value = 100000
                    }
                };
                await context.Coupons.AddRangeAsync(coupons);
                await context.SaveChangesAsync();
            }
        }
    }
}
