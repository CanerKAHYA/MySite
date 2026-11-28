using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // Yetenekler tablosu. Level: 0-100 arası yüzde.
    public class Skill : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
    }
}
