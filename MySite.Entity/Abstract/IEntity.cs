namespace MySite.Entity.Abstract
{
    // Tüm tablo sınıflarının uyduğu sözleşme.
    // Generic repository (IRepository<T>) bu interface sayesinde "T bir tablodur" diyebilir.
    public interface IEntity
    {
        int Id { get; set; }
    }
}
