using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Message
{
    public class MessageListDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    // İletişim formundan gelen veri. IsRead ve CreatedDate'i ziyaretçi değil sistem belirler.
    public class MessageCreateDto : IDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
