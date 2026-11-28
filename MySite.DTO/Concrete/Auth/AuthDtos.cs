using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Auth
{
    public class LoginDto : IDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ReturnUrl { get; set; }
    }

    // Giriş başarılı olunca UI'ya dönen bilgi (şifre hash'i asla dışarı çıkmaz).
    public class AdminUserDto : IDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class ChangePasswordDto : IDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
