using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySite.Entity.Concrete;

namespace MySite.DataProvider.Configurations
{
    // Fluent API ile tablo ayarları + örnek (seed) veriler.

    public class AboutConfiguration : IEntityTypeConfiguration<About>
    {
        public void Configure(EntityTypeBuilder<About> b)
        {
            b.ToTable("About");
            b.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            b.Property(x => x.Title).HasMaxLength(100).IsRequired();
            b.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            b.Property(x => x.ImageUrl).HasMaxLength(500);
            b.Property(x => x.Email).HasMaxLength(150);
            b.Property(x => x.Phone).HasMaxLength(30);
            b.Property(x => x.Location).HasMaxLength(100);
            b.Property(x => x.GithubUrl).HasMaxLength(500);
            b.Property(x => x.LinkedinUrl).HasMaxLength(500);

            b.HasData(new About
            {
                Id = 1,
                FullName = "Caner Kahya",
                Title = "Yazılım Geliştirici",
                Description = "ASP.NET Core, C# ve MSSQL ile katmanlı mimaride web uygulamaları geliştiriyorum. " +
                              "Bu site, NTP dönem sonu projesi olarak Clean Architecture ile hazırlanmıştır.",
                Email = "ornek@mail.com",
                Location = "Türkiye",
                GithubUrl = "https://github.com/",
                LinkedinUrl = "https://www.linkedin.com/"
            });
        }
    }

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> b)
        {
            b.ToTable("Category");
            b.Property(x => x.Name).HasMaxLength(50).IsRequired();
            b.HasIndex(x => x.Name).IsUnique();

            b.HasData(
                new Category { Id = 1, Name = "Web" },
                new Category { Id = 2, Name = "Mobil" },
                new Category { Id = 3, Name = "Masaüstü" });
        }
    }

    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> b)
        {
            b.ToTable("Project");
            b.Property(x => x.Title).HasMaxLength(100).IsRequired();
            b.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            b.Property(x => x.ImageUrl).HasMaxLength(500);
            b.Property(x => x.GithubUrl).HasMaxLength(500);
            b.Property(x => x.LiveUrl).HasMaxLength(500);

            // Bire-çok ilişki: Bir Category -> birçok Project. CategoryId yabancı anahtar.
            // Restrict: içinde proje olan kategori veritabanı seviyesinde de silinemez.
            b.HasOne(x => x.Category)
             .WithMany(c => c.Projects)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasData(
                new Project
                {
                    Id = 1, Title = "Portfolyo Sitesi", CategoryId = 1,
                    Description = "MSSQL, ASP.NET Core MVC ve katmanlı mimari ile geliştirilmiş, yönetim panelli kişisel portfolyo sitesi.",
                    GithubUrl = "https://github.com/", CreatedDate = new DateTime(2026, 11, 1)
                },
                new Project
                {
                    Id = 2, Title = "Görev Takip Uygulaması", CategoryId = 2,
                    Description = "Günlük görevleri kategorilere ayırıp hatırlatma gönderen mobil uygulama.",
                    CreatedDate = new DateTime(2026, 6, 15)
                });
        }
    }

    public class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> b)
        {
            b.ToTable("Skill", t => t.HasCheckConstraint("CK_Skill_Level", "[Level] BETWEEN 0 AND 100"));
            b.Property(x => x.Name).HasMaxLength(50).IsRequired();

            b.HasData(
                new Skill { Id = 1, Name = "C#", Level = 85 },
                new Skill { Id = 2, Name = "ASP.NET Core MVC", Level = 80 },
                new Skill { Id = 3, Name = "MSSQL", Level = 75 },
                new Skill { Id = 4, Name = "HTML / CSS", Level = 80 },
                new Skill { Id = 5, Name = "JavaScript", Level = 65 });
        }
    }

    public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
    {
        public void Configure(EntityTypeBuilder<Experience> b)
        {
            b.ToTable("Experience");
            b.Property(x => x.Company).HasMaxLength(100).IsRequired();
            b.Property(x => x.Position).HasMaxLength(100).IsRequired();
            b.Property(x => x.Description).HasMaxLength(1000);
            b.Property(x => x.StartDate).HasColumnType("date");
            b.Property(x => x.EndDate).HasColumnType("date");

            b.HasData(
                new Experience
                {
                    Id = 1, Company = "Örnek Üniversitesi", Position = "Bilgisayar Programcılığı Öğrencisi",
                    Description = "Nesne tabanlı programlama, veritabanı ve web programlama dersleri.",
                    StartDate = new DateTime(2025, 9, 15)
                },
                new Experience
                {
                    Id = 2, Company = "Örnek Yazılım A.Ş.", Position = "Stajyer Yazılım Geliştirici",
                    Description = "ASP.NET Core ile kurum içi web uygulamalarının geliştirilmesine destek.",
                    StartDate = new DateTime(2026, 7, 1), EndDate = new DateTime(2026, 8, 31)
                });
        }
    }

    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> b)
        {
            b.ToTable("Message");
            b.Property(x => x.Name).HasMaxLength(100).IsRequired();
            b.Property(x => x.Email).HasMaxLength(150).IsRequired();
            b.Property(x => x.Subject).HasMaxLength(150).IsRequired();
            b.Property(x => x.Content).HasMaxLength(3000).IsRequired();
            b.Property(x => x.IsRead).HasDefaultValue(false);
        }
    }

    public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
    {
        public void Configure(EntityTypeBuilder<AdminUser> b)
        {
            b.ToTable("AdminUser");
            b.Property(x => x.UserName).HasMaxLength(50).IsRequired();
            b.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.UserName).IsUnique();
            // İlk admin, uygulama ilk açıldığında appsettings.json'daki bilgilerle oluşturulur (şifre hash'lenerek).
        }
    }
}
