using Broning.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Broning.Data
{
    public class BroningDbContext : IdentityDbContext<ApplicationUser>
    {
        public BroningDbContext(DbContextOptions<BroningDbContext> dbContextOptions) : base(dbContextOptions)
        {
           
        }

        public DbSet<Booking> Bookings{ get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<ProviderStaff> ProviderStaffs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Service> Services { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var superAdminRoleId = "7932c77d-6a44-45f7-86c2-6871bc6df5fb";
            var adminRoleId = "1d512749-a6f2-4d19-95d5-bee670686c12";
            var customerRoleId = "7df0b695-4079-4d37-a997-8ba45ead3f1e";
            var providerRoleId = "c6aa89ed-9b0e-43dc-a689-8d950aa4be5c";

            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = superAdminRoleId,
                    ConcurrencyStamp = superAdminRoleId,
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN"
                },
                new IdentityRole
                {
                    Id = adminRoleId,
                    ConcurrencyStamp = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = customerRoleId,
                    ConcurrencyStamp = customerRoleId,
                    Name = "Customer",
                    NormalizedName = "CUSTOMER"
                },
                new IdentityRole
                {
                    Id = providerRoleId,
                    ConcurrencyStamp = providerRoleId,
                    Name = "Provider",
                    NormalizedName = "PROVIDER"
                }


            };

            modelBuilder.Entity<Booking>()
                .Property(b => b.Details)
                .HasColumnType("jsonb");

            modelBuilder.Entity<IdentityRole>().HasData(roles);

        }
    }
}
