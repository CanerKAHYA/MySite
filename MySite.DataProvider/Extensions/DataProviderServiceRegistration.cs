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

            // Yeni (boş) canlı veritabanı ilk açıldığında Caner Kahya profil ve 5 örnek proje görselini hazırla
            var about = context.Abouts.FirstOrDefault();
            if (about != null && (about.FullName == "Burak Kam" || about.Email == "ornek@mail.com"))
            {
                about.FullName = "Caner Kahya";
                about.Location = "Türkiye, İzmir";
                about.Email = "canerkahya2008@gmail.com";
                about.GithubUrl = "https://github.com/CanerKAHYA";
            }

            var p1 = context.Projects.FirstOrDefault(p => p.Id == 1);
            if (p1 != null && string.IsNullOrWhiteSpace(p1.ImageUrl))
                p1.ImageUrl = "/images/projects/portfolio-web.jpg";

            var p2 = context.Projects.FirstOrDefault(p => p.Id == 2);
            if (p2 != null && string.IsNullOrWhiteSpace(p2.ImageUrl))
                p2.ImageUrl = "/images/projects/task-mobile.jpg";

            if (!context.Projects.Any(p => p.Title == "Kafe & Restoran POS Sistemi"))
            {
                context.Projects.Add(new MySite.Entity.Concrete.Project
                {
                    Title = "Kafe & Restoran POS Sistemi",
                    Description = "Masa takibi, hızlı sipariş yönetimi, mutfak ekranı senkronizasyonu ve günlük ciro raporlaması sunan C# tabanlı modern masaüstü otomasyon uygulaması. Katmanlı mimari ve MSSQL veritabanı ile yüksek performanslı çalışır.",
                    ImageUrl = "/images/projects/pos-desktop.jpg",
                    GithubUrl = "https://github.com/CanerKAHYA",
                    CategoryId = 3,
                    CreatedDate = new DateTime(2026, 12, 7)
                });
            }

            if (!context.Projects.Any(p => p.Title == "E-Ticaret & Stok Yönetimi"))
            {
                context.Projects.Add(new MySite.Entity.Concrete.Project
                {
                    Title = "E-Ticaret & Stok Yönetimi",
                    Description = "ASP.NET Core MVC ve Entity Framework Core ile geliştirilmiş; ürün varyantları, dinamik sepet, sipariş takibi ve gerçek zamanlı stok uyarıları içeren uçtan uca modern web ticaret platformu.",
                    ImageUrl = "/images/projects/ecommerce-web.jpg",
                    GithubUrl = "https://github.com/CanerKAHYA",
                    LiveUrl = "https://github.com/CanerKAHYA",
                    CategoryId = 1,
                    CreatedDate = new DateTime(2026, 11, 24)
                });
            }

            if (!context.Projects.Any(p => p.Title == "Finans & Harcama Analizör"))
            {
                context.Projects.Add(new MySite.Entity.Concrete.Project
                {
                    Title = "Finans & Harcama Analizör",
                    Description = "Kişisel bütçe planlama, kategori bazlı aylık harcama grafikleri ve akıllı tasarruf hedefleri sunan sade ve hızlı mobil finans takip uygulaması.",
                    ImageUrl = "/images/projects/finance-mobile.jpg",
                    GithubUrl = "https://github.com/CanerKAHYA",
                    CategoryId = 2,
                    CreatedDate = new DateTime(2026, 11, 9)
                });
            }

            context.SaveChanges();
        }
    }
}
