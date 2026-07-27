using Microsoft.AspNetCore.Http;

namespace DocFlow.Api.Helpers;

public static class CookieAuthHelper
{
    private const string RefreshTokenCookieName = "refresh_token";
    private const string RefreshTokenCookiePath = "/api/auth";

    public static void SetAccessTokenCookie(this HttpResponse response, string accessToken, bool secure = true)
    {
        response.Cookies.Append("access_token", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromHours(8)
        });
    }

    public static void SetRefreshTokenCookie(this HttpResponse response, string refreshToken, bool secure = true)
    {
        response.Cookies.Append(RefreshTokenCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Strict,
            Path = RefreshTokenCookiePath,
            MaxAge = TimeSpan.FromDays(7)
        });
    }

    public static void ClearAccessTokenCookie(this HttpResponse response)
    {
        response.Cookies.Delete("access_token", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });
    }

    public static void ClearRefreshTokenCookie(this HttpResponse response)
    {
        response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = RefreshTokenCookiePath
        });
    }
}
