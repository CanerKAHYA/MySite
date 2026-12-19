using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Project
{
    public class ProjectListDto : IDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // Id yok: Id'yi veritabanı verir.
    public class ProjectCreateDto : IDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public int CategoryId { get; set; }
    }

    public class ProjectUpdateDto : ProjectCreateDto, IUpdateDto
    {
        public int Id { get; set; }
    }
}
