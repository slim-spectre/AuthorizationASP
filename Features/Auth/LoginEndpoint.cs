using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

public static class LoginEndpoint
{
    public static void MapLoginEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/login", async (LoginRequest req,
    AppDbContext db,
    TokenService tokenService,
    IOptions<JwtOptions> config,
    HttpContext ctx,
    IPasswordHasher<User> passwordHasher) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

            if (user is null)
                return Results.Unauthorized();

            var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return Results.Unauthorized();
            }

            var accessToken = tokenService.GenerateAccessToken(user);
            var rawRefreshToken = tokenService.GenerateRefreshToken();
            var refreshDays = config.Value.RefreshTokenExpirationDays;

            db.RefreshTokens.Add(new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = tokenService.HashToken(rawRefreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            });
            await db.SaveChangesAsync();

            SetRefreshTokenCookie.SetRefreshTokenCookiee(ctx, rawRefreshToken, refreshDays);

            return Results.Ok(new { AccessToken = accessToken });
        });
    }

    public record LoginRequest(string Email, string Password);
}