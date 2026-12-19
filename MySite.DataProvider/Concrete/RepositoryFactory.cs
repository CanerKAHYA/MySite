using Microsoft.EntityFrameworkCore;
using MySite.Core.Abstract;
using MySite.Entity.Abstract;

namespace MySite.DataProvider.Concrete
{
    // Factory (fabrika) deseni: repository nesnelerini üretme işi TEK bir yerde toplanır.
    // Servisler "bana Project repository'si ver" der; hangi sınıfın (EfRepository),
    // hangi DbContext ile oluşturulduğunu bilmez.
    // Yarın EF Core yerine Dapper/ADO.NET kullanılırsa sadece bu sınıftaki "new" satırları değişir;
    // Core ve UI katmanlarında hiçbir kod değişmez.
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly IDbContextFactory<MySiteDbContext> _contextFactory;

        public RepositoryFactory(IDbContextFactory<MySiteDbContext> contextFactory)
            => _contextFactory = contextFactory;

        // Factory: her repository kendi DbContext'i ile üretilir ve onun sahibi olur.
        // Bu sayede repository Dispose edildiğinde yalnızca kendi bağlantısını kapatır,
        // aynı istekteki diğer repository'ler etkilenmez.
        public IRepository<T> Create<T>() where T : class, IEntity
            => new EfRepository<T>(_contextFactory.CreateDbContext());

        // Factory: tabloya özel sorguları olan Project repository'sini üretir.
        public IProjectRepository CreateProjectRepository()
            => new ProjectRepository(_contextFactory.CreateDbContext());
    }
}
