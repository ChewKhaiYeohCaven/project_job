using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Controller.Data;

namespace Identity.Configurations.Entities
{
    public class UserSeed : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Create the user instance first so we can pass it to the hasher.
            var admin = new User
            {
                Id = "3781efa7-66dc-47f0-860f-e506d04102e4",
                UserName = "admin@localhost.com",
                NormalizedUserName = "ADMIN@LOCALHOST.COM",
                Email = "admin@localhost.com",
                NormalizedEmail = "ADMIN@LOCALHOST.COM",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = true,
                ConcurrencyStamp = "c9f1b6a0-8a4e-4d2a-9f7b-3e5d6a1b0003",
                SecurityStamp = "e1a2b3c4-d5f6-4789-9012-abcdef123456"
            };

            var hasher = new PasswordHasher<User>();
            admin.PasswordHash = hasher.HashPassword(admin, "P@ssword1");

            builder.HasData(admin);
        }
    }
}