using MySite.DTO.Concrete.About;
using MySite.DTO.Concrete.Category;
using MySite.DTO.Concrete.Experience;
using MySite.DTO.Concrete.Message;
using MySite.DTO.Concrete.Project;
using MySite.DTO.Concrete.Skill;
using MySite.Entity.Concrete;

namespace MySite.Core.Mapping
{
    // Entity <-> DTO dönüşümleri tek yerde toplanır (AutoMapper yerine elle eşleme).
    public static class MappingExtensions
    {
        // ---- About ----
        public static AboutDto ToDto(this About e) => new()
        {
            Id = e.Id, FullName = e.FullName, Title = e.Title, Description = e.Description,
            ImageUrl = e.ImageUrl, Email = e.Email, Phone = e.Phone, Location = e.Location,
            GithubUrl = e.GithubUrl, LinkedinUrl = e.LinkedinUrl
        };

        public static void MapTo(this AboutDto d, About e)
        {
            e.FullName = d.FullName.Trim(); e.Title = d.Title.Trim(); e.Description = d.Description.Trim();
            e.ImageUrl = d.ImageUrl; e.Email = d.Email; e.Phone = d.Phone; e.Location = d.Location;
            e.GithubUrl = d.GithubUrl; e.LinkedinUrl = d.LinkedinUrl;
        }

        // ---- Category ----
        public static CategoryUpdateDto ToUpdateDto(this Category e) => new() { Id = e.Id, Name = e.Name };
        public static void MapTo(this CategoryCreateDto d, Category e) => e.Name = d.Name.Trim();

        // ---- Project ----
        public static ProjectListDto ToListDto(this Project e) => new()
        {
            Id = e.Id, Title = e.Title, Description = e.Description, ImageUrl = e.ImageUrl,
            GithubUrl = e.GithubUrl, LiveUrl = e.LiveUrl, CreatedDate = e.CreatedDate,
            CategoryId = e.CategoryId, CategoryName = e.Category?.Name ?? string.Empty
        };

        public static ProjectUpdateDto ToUpdateDto(this Project e) => new()
        {
            Id = e.Id, Title = e.Title, Description = e.Description, ImageUrl = e.ImageUrl,
            GithubUrl = e.GithubUrl, LiveUrl = e.LiveUrl, CategoryId = e.CategoryId
        };

        public static void MapTo(this ProjectCreateDto d, Project e)
        {
            e.Title = d.Title.Trim(); e.Description = d.Description.Trim(); e.ImageUrl = d.ImageUrl;
            e.GithubUrl = d.GithubUrl; e.LiveUrl = d.LiveUrl; e.CategoryId = d.CategoryId;
        }

        // ---- Skill ----
        public static SkillListDto ToListDto(this Skill e) => new() { Id = e.Id, Name = e.Name, Level = e.Level };
        public static SkillUpdateDto ToUpdateDto(this Skill e) => new() { Id = e.Id, Name = e.Name, Level = e.Level };
        public static void MapTo(this SkillCreateDto d, Skill e) { e.Name = d.Name.Trim(); e.Level = d.Level; }

        // ---- Experience ----
        public static ExperienceListDto ToListDto(this Experience e) => new()
        {
            Id = e.Id, Company = e.Company, Position = e.Position, Description = e.Description,
            StartDate = e.StartDate, EndDate = e.EndDate
        };

        public static ExperienceUpdateDto ToUpdateDto(this Experience e) => new()
        {
            Id = e.Id, Company = e.Company, Position = e.Position, Description = e.Description,
            StartDate = e.StartDate, EndDate = e.EndDate
        };

        public static void MapTo(this ExperienceCreateDto d, Experience e)
        {
            e.Company = d.Company.Trim(); e.Position = d.Position.Trim(); e.Description = d.Description;
            e.StartDate = d.StartDate; e.EndDate = d.EndDate;
        }

        // ---- Message ----
        public static MessageListDto ToListDto(this Message e) => new()
        {
            Id = e.Id, Name = e.Name, Email = e.Email, Subject = e.Subject, Content = e.Content,
            IsRead = e.IsRead, CreatedDate = e.CreatedDate
        };
    }
}
