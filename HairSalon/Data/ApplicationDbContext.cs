using HairSalon.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Reservation> Reservations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Service)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var adminRoleId = "admin-role-id";
            var userRoleId = "user-role-id";

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = userRoleId, Name = "User", NormalizedName = "USER" }
            );

            var adminUserId = "admin-user-id";
            var adminUser = new AppUser
            {
                Id = adminUserId,
                UserName = "admin@admin.pl",
                NormalizedUserName = "ADMIN@ADMIN.PL",
                Email = "admin@admin.pl",
                NormalizedEmail = "ADMIN@ADMIN.PL",
                FirstName = "Admin",
                LastName = "System",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var hasher = new PasswordHasher<AppUser>();
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "admin123");

            modelBuilder.Entity<AppUser>().HasData(adminUser);
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { UserId = adminUserId, RoleId = adminRoleId }
            );

            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Strzy¿enie mêskie", Description = "Profesjonalne strzy¿enie w³osów dla mê¿czyzn", Price = 40.00m, DurationMinutes = 30 },
                new Service { Id = 2, Name = "Strzy¿enie damskie", Description = "Profesjonalne strzy¿enie i stylizacja w³osów dla kobiet", Price = 60.00m, DurationMinutes = 45 },
                new Service { Id = 3, Name = "Farbowanie w³osów", Description = "Profesjonalne farbowanie w³osów wybieranym kolorem", Price = 80.00m, DurationMinutes = 60 },
                new Service { Id = 4, Name = "Zabiegi pielêgnacyjne", Description = "Regeneruj¹ce zabiegi pielêgnacyjne do w³osów", Price = 50.00m, DurationMinutes = 40 }
            );
        }
    }
}
