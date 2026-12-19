using MySite.DTO.Concrete.About;
using MySite.DTO.Concrete.Category;
using MySite.DTO.Concrete.Experience;
using MySite.DTO.Concrete.Project;
using MySite.DTO.Concrete.Skill;

namespace MySite.UI.Models
{
    public class HomeIndexViewModel
    {
        public AboutDto About { get; set; } = new();
        public List<SkillListDto> Skills { get; set; } = new();
        public List<ProjectListDto> Projects { get; set; } = new();
    }

    public class AboutPageViewModel
    {
        public AboutDto About { get; set; } = new();
        public List<ExperienceListDto> Experiences { get; set; } = new();
    }

    public class ProjectsViewModel
    {
        public List<ProjectListDto> Projects { get; set; } = new();
        public List<CategoryListDto> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
    }
}
