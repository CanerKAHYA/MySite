using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MySite.DataProvider.Concrete
{
    // Sadece "dotnet ef migrations add ..." / Add-Migration komutları için kullanılır (tasarım zamanı).
    // Uygulama çalışırken bağlantı cümlesi UI'daki appsettings.json'dan okunur.
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MySiteDbContext>
    {
        public MySiteDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<MySiteDbContext>()
                .UseSqlServer("Server=.\\SQLEXPRESS;Database=MySiteDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True")
                .Options;
            return new MySiteDbContext(options);
        }
    }
}
