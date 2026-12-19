using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Skill
{
    public class SkillListDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
    }

    public class SkillCreateDto : IDto
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
    }

    public class SkillUpdateDto : SkillCreateDto, IUpdateDto
    {
        public int Id { get; set; }
    }
}
