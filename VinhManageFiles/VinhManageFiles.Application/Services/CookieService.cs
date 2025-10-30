using Microsoft.AspNetCore.Http;
using VinhManageFiles.Application.Common.Interfaces;
namespace VinhManageFiles.Application.Services;

public class CookieService(IHttpContextAccessor httpContextAccessor) : ICookieService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public void Append(string key, string value)
    {
        var cookieOptions = new CookieOptions
        {
            Path = "/",
            HttpOnly = true,
            Secure = false, // Change in production
            SameSite = SameSiteMode.Lax,
        };

        _httpContextAccessor.HttpContext?.Response.Cookies.Append(key, value, cookieOptions);
    }

    public void Delete(string key)
    {
        var cookieOptions = new CookieOptions
        {
            Path = "/",
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax
        };

        _httpContextAccessor.HttpContext?.Response.Cookies.Delete(key, cookieOptions);
    }
}