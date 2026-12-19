using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySite.Core.Abstract;
using MySite.DataProvider.Concrete;

namespace MySite.DataProvider.Extensions
{
    // DataProvider katmanının servis kayıtları.
    // UI'daki Program.cs EF Core'u hiç bilmeden sadece AddDataProvider(...) çağırır.
    // Teknoloji değişirse (EF -> Dapper) sadece bu dosya ve Concrete sınıflar değişir.
    public static class DataProviderServiceRegistration
    {
        public static IServiceCollection AddDataProvider(this IServiceCollection services, string connectionString)
        {
            services.AddDbContextFactory<MySiteDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IRepositoryFactory, RepositoryFactory>();
            return services;
        }

        // Bekleyen migration'ları veritabanına uygular (veritabanı yoksa oluşturur).
        // Update-Database komutunu elle çalıştırmaya gerek kalmaz.
        public static void ApplyDatabaseMigrations(this IServiceProvider provider)
        {
            using var scope = provider.CreateScope();
            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MySiteDbContext>>();
            using var context = factory.CreateDbContext();
            context.Database.Migrate();
        }
    }
}
