using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using MySite.DTO.Concrete.Auth;
using MySite.UI.Abstract;

namespace MySite.UI.Concrete
{
    // Cookie Authentication işlemlerini gerçekleştiren somut UI servisi.
    public class CookieAuthService : ICookieAuthService
    {
        public async Task SignInAsync(HttpContext httpContext, AdminUserDto user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        public Task SignOutAsync(HttpContext httpContext)
            => httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
