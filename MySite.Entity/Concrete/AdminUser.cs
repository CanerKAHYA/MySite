using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // Yönetim paneline giriş yapan kullanıcı. Şifre düz metin değil, hash olarak saklanır.
    public class AdminUser : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
