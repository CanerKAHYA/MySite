using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MySite.Core.Abstract;
using MySite.DataProvider.Concrete;
using MySite.Entity.Abstract;

namespace MySite.DataProvider.Abstract
{
    // Soyut temel repository: Core'daki IRepository<T> sözleşmesini EF Core ile uygular.
    // "abstract" olduğu için doğrudan new'lenemez; EfRepository<T> ve ProjectRepository bundan türer.
    public abstract class EfRepositoryBase<T> : IRepository<T> where T : class, IEntity
    {
        protected readonly MySiteDbContext Context;
        protected readonly DbSet<T> Set;
        private bool _disposed;

        protected EfRepositoryBase(MySiteDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public virtual List<T> GetAll(Expression<Func<T, bool>>? filter = null)
            => filter is null ? Set.ToList() : Set.Where(filter).ToList();

        public virtual T? GetById(int id) => Set.Find(id);

        public virtual T? Get(Expression<Func<T, bool>> filter) => Set.FirstOrDefault(filter);

        public virtual bool Any(Expression<Func<T, bool>> filter) => Set.Any(filter);

        public virtual int Count(Expression<Func<T, bool>>? filter = null)
            => filter is null ? Set.Count() : Set.Count(filter);

        public virtual void Add(T entity)
        {
            Set.Add(entity);
            Context.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            Set.Update(entity);
            Context.SaveChanges();
        }

        public virtual void Delete(T entity)
        {
            Set.Remove(entity);
            Context.SaveChanges();
        }

        // Dispose: Repository işini bitirince elindeki DbContext'i kapatır.
        // DbContext kapanınca SQL Server bağlantısı bağlantı havuzuna (connection pool) geri verilir.
        // Kapatılmazsa bağlantılar açık kalır, havuz dolar ve site yavaşlar / hata verir.
        // Servislerde "using var repo = ..." yazıldığı için blok sonunda bu metot otomatik çağrılır.
        public void Dispose()
        {
            Dispose(true);
            // Kaynaklar elle temizlendi; Garbage Collector'ın ayrıca finalizer çalıştırmasına gerek yok.
            GC.SuppressFinalize(this);
        }

        // Standart Dispose deseni: alt sınıflar kendi kaynaklarını eklemek için override edebilir.
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return; // iki kez Dispose edilirse hata vermesin
            if (disposing)
            {
                Context.Dispose();
            }
            _disposed = true;
        }
    }
}
