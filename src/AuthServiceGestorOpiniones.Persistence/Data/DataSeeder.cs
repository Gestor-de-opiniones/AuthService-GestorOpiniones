using AuthServiceGestorOpiniones.Domain.Entities;
using AuthServiceGestorOpiniones.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace AuthServiceGestorOpiniones.Persistence.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if(!await context.Users.AnyAsync())
        {
            var passwordHasher = new PasswordHashService();
            var profileId = UuidGenerator.GenerateUserId();
            var emailId = UuidGenerator.GenerateUserId();
            var userId = UuidGenerator.GenerateUserId();

            var adminUser = new User
            {
                Id = userId,
                Name = "ADMINB",
                Surname =  "ADMINB",
                Username = "ADMINB",
                Email = "ADMINB",
                Password = passwordHasher.HashPassword("Admin1234!"),
                Status = true,
                UserProfile = new UserProfile
                {
                    Id = profileId,
                    UserId = userId,
                    ProfilePicture = string.Empty,
                    Phone = string.Empty
                },
                UserEmail = new UserEmail
                {
                    Id = emailId,
                    UserId = userId,
                    EmailVerified = true,
                    EmailVerificationToken = null,
                    EmailVerificationTokenExpiry = null
                },
                UserPasswordReset = new UserPasswordReset
                {
                    Id = UuidGenerator.GenerateUserId(),
                    UserId = userId,
                    PasswordResetToken = null,
                    PasswordResetTokenExpiry = null
                }
            };

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}