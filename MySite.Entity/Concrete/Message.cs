using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // İletişim formundan gelen mesajlar
    public class Message : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
