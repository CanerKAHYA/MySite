using MySite.DataProvider.Abstract;
using MySite.Entity.Abstract;

namespace MySite.DataProvider.Concrete
{
    // Generic repository: About, Category, Skill, Experience, Message, AdminUser...
    // her tablo için ayrı CRUD sınıfı yazmak yerine bu tek sınıf kullanılır.
    public class EfRepository<T> : EfRepositoryBase<T> where T : class, IEntity
    {
        public EfRepository(MySiteDbContext context) : base(context)
        {
        }
    }
}
