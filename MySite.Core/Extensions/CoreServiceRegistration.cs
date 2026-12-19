using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MySite.Core.Abstract;
using MySite.Core.Concrete;
using MySite.DTO.Validators;

namespace MySite.Core.Extensions
{
    // Core katmanının servis kayıtları. UI'daki Program.cs sadece services.AddCoreServices() çağırır.
    public static class CoreServiceRegistration
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            // DTO katmanındaki tüm FluentValidation validator'larını otomatik bulup kaydeder.
            services.AddValidatorsFromAssemblyContaining<ProjectCreateDtoValidator>();

            services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<IExperienceService, ExperienceService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDashboardService, DashboardService>();

            return services;
        }
    }
}
