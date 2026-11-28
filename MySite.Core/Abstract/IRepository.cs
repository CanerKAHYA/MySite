using System.Linq.Expressions;
using MySite.Entity.Abstract;

namespace MySite.Core.Abstract
{
    // Repository sözleşmesi: "NE yapılacağını" söyler, "NASIL" yapılacağını söylemez.
    // Core bu interface'i tanır; EF Core, ADO.NET, Dapper gibi teknolojileri tanımaz.
    // IDisposable: repository işi bitince kullandığı kaynakları (bağlantı / DbContext) serbest bırakır.
    public interface IRepository<T> : IDisposable where T : class, IEntity
    {
        List<T> GetAll(Expression<Func<T, bool>>? filter = null);
        T? GetById(int id);
        T? Get(Expression<Func<T, bool>> filter);
        bool Any(Expression<Func<T, bool>> filter);
        int Count(Expression<Func<T, bool>>? filter = null);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
