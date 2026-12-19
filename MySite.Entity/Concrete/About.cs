using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // "Hakkımda" tablosu (tek satır tutulur)
    public class About : BaseEntity
    {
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
