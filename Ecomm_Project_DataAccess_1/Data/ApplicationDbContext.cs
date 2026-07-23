using Ecomm_Project_1.Models;          // Your Models
using Ecomm_Project_DataAccess_1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // If using Identity
using Microsoft.EntityFrameworkCore;   // For DbContext, DbSet
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecomm_Project_DataAccess_1.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for your tables
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CoverType> CoverTypes { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<UserAddress> Addresses { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<RefundOtp> RefundOtps { get; set; }
        //public DbSet<Blog> Blogs { get; set; }

        public IEnumerable<object> UserAddresses { get; internal set; }

        // ApplicationUsers table is managed by IdentityDbContext

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: configure relationships, default values, constraints, etc.
        }
    }
}
