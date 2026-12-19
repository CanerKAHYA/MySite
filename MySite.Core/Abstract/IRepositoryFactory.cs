using MySite.Entity.Abstract;

namespace MySite.Core.Abstract
{
    // Factory (fabrika) sözleşmesi: servisler repository'leri "new" ile değil bu fabrikadan ister.
    // Hangi somut sınıfın (EfRepository, DapperRepository...) üretileceğini servis bilmez.
    public interface IRepositoryFactory
    {
        IRepository<T> Create<T>() where T : class, IEntity;
        IProjectRepository CreateProjectRepository();
    }
}
