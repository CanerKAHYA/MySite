namespace MySite.Entity.Abstract
{
    // Soyut (abstract) temel sınıf: doğrudan "new BaseEntity()" yapılamaz,
    // sadece tablolar tarafından miras alınır. Ortak kolon olan Id burada tanımlanır.
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }
    }
}
