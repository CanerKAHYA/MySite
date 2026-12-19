using Microsoft.EntityFrameworkCore;
using MySite.Entity.Concrete;

namespace MySite.DataProvider.Concrete
{
    // EF Core'un veritabanı ile konuşan sınıfı. Her DbSet bir tabloya karşılık gelir.
    public class MySiteDbContext : DbContext
    {
        public MySiteDbContext(DbContextOptions<MySiteDbContext> options) : base(options)
        {
        }

        public DbSet<About> Abouts => Set<About>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Experience> Experiences => Set<Experience>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını uygular
            // (kolon uzunlukları, ilişkiler, örnek veriler).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MySiteDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
