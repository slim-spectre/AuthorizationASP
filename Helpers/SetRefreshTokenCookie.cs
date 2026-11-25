public static class SetRefreshTokenCookie
{
    public static void SetRefreshTokenCookiee(HttpContext ctx, string refreshToken, int days)
{
    ctx.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
    {
        HttpOnly = true,                    
        Secure = ctx.Request.IsHttps,                      
        SameSite = SameSiteMode.Strict,    
        Expires = DateTimeOffset.UtcNow.AddDays(days),
        Path = "/"                      
    });
}
}