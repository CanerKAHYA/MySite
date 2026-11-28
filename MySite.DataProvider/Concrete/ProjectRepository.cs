using Microsoft.EntityFrameworkCore;
using MySite.Core.Abstract;
using MySite.DataProvider.Abstract;
using MySite.Entity.Concrete;

namespace MySite.DataProvider.Concrete
{
    // Project tablosuna özel sorgular (Category ilişkisini Include ile birlikte getirme).
    public class ProjectRepository : EfRepositoryBase<Project>, IProjectRepository
    {
        public ProjectRepository(MySiteDbContext context) : base(context)
        {
        }

        public List<Project> GetAllWithCategory(int? categoryId = null)
        {
            IQueryable<Project> query = Set.Include(p => p.Category);
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);
            return query.AsNoTracking().ToList();
        }

        public Project? GetByIdWithCategory(int id)
            => Set.Include(p => p.Category).AsNoTracking().FirstOrDefault(p => p.Id == id);
    }
}
