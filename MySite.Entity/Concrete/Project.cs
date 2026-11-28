using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // Projeler tablosu. CategoryId -> Category tablosuna yabancı anahtar (foreign key).
    public class Project : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public DateTime CreatedDate { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
