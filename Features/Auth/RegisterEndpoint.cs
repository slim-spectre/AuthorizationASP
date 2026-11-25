using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class RegisterEndpoint
{
    public static void MapRegisterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/register", async (
            RegisterRequest req,
            AppDbContext db,
            IPasswordHasher<User> passwordHasher) =>
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
            {
                return Results.Problem(
                    detail: "Email is required and password must be at least 6 characters long.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var normalizedEmail = req.Email.Trim().ToLowerInvariant();
            var emailExists = await db.Users.AnyAsync(u => u.Email == normalizedEmail);
            if (emailExists)
            {
                return Results.Problem(
                    detail: "User with this email already exists.",
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                Role = "User"
            };

            user.PasswordHash = passwordHasher.HashPassword(user, req.Password);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Created($"/users/{user.Id}", new { user.Id, user.Email, user.Role });
        });
    }
}

public record RegisterRequest(string Email, string Password);