using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.About
{
    // Hakkımda tek kayıt olduğu için hem gösterme hem güncelleme için aynı DTO kullanılır.
    public class AboutDto : IUpdateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Location { get; set; }
        public string? GithubUrl { get; set; }
        public string? LinkedinUrl { get; set; }
    }
}
