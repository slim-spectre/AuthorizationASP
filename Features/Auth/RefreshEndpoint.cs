using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


public static class RefreshEndpoint
{
    public static void MapRefreshEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/refresh", async (AppDbContext db,
    TokenService tokenService,
    IOptions<JwtOptions> config,
    HttpContext ctx,
    ILogger<Program> logger) =>
        {
        if (!ctx.Request.Cookies.TryGetValue("refreshToken", out var rawRefreshToken) || string.IsNullOrEmpty(rawRefreshToken))
        {
            return Results.Unauthorized();
        }

        var tokenHash = tokenService.HashToken(rawRefreshToken);
        var storedToken = await db.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        if (storedToken is null)
        {
            return Results.Unauthorized();
        }
        if (storedToken.IsRevoked || storedToken.IsUsed)
            {
                logger.LogWarning("SECURITY ALERT: Reuse of refresh token detected for User {UserId}!", storedToken.UserId);
                await db.RefreshTokens.Where(t => t.UserId == storedToken.UserId && !t.IsRevoked).ExecuteUpdateAsync(s => s.SetProperty(t => t.IsRevoked, true));
                ctx.Response.Cookies.Delete("refreshToken", new CookieOptions { Path = "/" });
                return Results.Unauthorized();
            }
            if (storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return Results.Unauthorized();
            }
            storedToken.IsUsed = true;

            var newAccessToken = tokenService.GenerateAccessToken(storedToken.User);
            var newRawRefreshToken = tokenService.GenerateRefreshToken();
            var refreshDays = config.Value.RefreshTokenExpirationDays;

            db.RefreshTokens.Add(new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = storedToken.UserId,
                TokenHash = tokenService.HashToken(newRawRefreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            });

            await db.SaveChangesAsync();

            SetRefreshTokenCookie.SetRefreshTokenCookiee(ctx, newRawRefreshToken, refreshDays);

            return Results.Ok(new { AccessToken = newAccessToken });
        });
    }
}