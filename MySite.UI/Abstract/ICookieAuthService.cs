using Microsoft.AspNetCore.Http;
using MySite.DTO.Concrete.Auth;

namespace MySite.UI.Abstract
{
    // UI katmanı kimlik doğrulama çerezi (cookie) sözleşmesi.
    public interface ICookieAuthService
    {
        Task SignInAsync(HttpContext httpContext, AdminUserDto user);
        Task SignOutAsync(HttpContext httpContext);
    }
}
