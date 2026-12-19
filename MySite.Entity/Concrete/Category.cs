using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // Proje kategorisi (Web, Mobil, Masaüstü...)
    // Bir Category'nin birden çok Project'i olur (bire-çok ilişki).
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
