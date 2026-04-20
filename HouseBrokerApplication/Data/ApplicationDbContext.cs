using HouseBrokerApplication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HouseBrokerApplication.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        

        public DbSet<PropertyListing> PropertyListings { get; set; }
        public DbSet<CommissionRule> CommissionRules { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PropertyListing>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CommissionAmount).HasColumnType("decimal(18,2)");

                
            });

        
        }

        


    }
}