using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Experience
{
    public class ExperienceListDto : IDto
    {
        public int Id { get; set; }
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ExperienceCreateDto : IDto
    {
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; }
    }

    public class ExperienceUpdateDto : ExperienceCreateDto, IUpdateDto
    {
        public int Id { get; set; }
    }
}
