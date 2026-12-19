using MySite.Entity.Concrete;

namespace MySite.Core.Abstract
{
    // Tabloya özel sorgular gerektiğinde generic repository genişletilir.
    // Projeler listelenirken kategori adı da gerektiği için ilişkili veri (Category) birlikte getirilir.
    public interface IProjectRepository : IRepository<Project>
    {
        List<Project> GetAllWithCategory(int? categoryId = null);
        Project? GetByIdWithCategory(int id);
    }
}
