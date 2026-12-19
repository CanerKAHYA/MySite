using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.About;
using MySite.DTO.Concrete.Auth;
using MySite.DTO.Concrete.Category;
using MySite.DTO.Concrete.Experience;
using MySite.DTO.Concrete.Message;
using MySite.DTO.Concrete.Project;
using MySite.DTO.Concrete.Skill;

namespace MySite.Core.Abstract
{
    // Servis sözleşmeleri. UI sadece bu interface'leri tanır; Entity veya veritabanı görmez, DTO alır/verir.

    public interface IAboutService
    {
        AboutDto Get();
        ServiceResult Update(AboutDto dto);
    }

    public interface ICategoryService
    {
        List<CategoryListDto> GetAll();
        CategoryUpdateDto? GetForEdit(int id);
        ServiceResult Add(CategoryCreateDto dto);
        ServiceResult Update(CategoryUpdateDto dto);
        ServiceResult Delete(int id);
    }

    public interface IProjectService
    {
        List<ProjectListDto> GetAll(int? categoryId = null);
        ProjectListDto? GetById(int id);
        ProjectUpdateDto? GetForEdit(int id);
        ServiceResult Add(ProjectCreateDto dto);
        ServiceResult Update(ProjectUpdateDto dto);
        ServiceResult Delete(int id);
    }

    public interface ISkillService
    {
        List<SkillListDto> GetAll();
        SkillUpdateDto? GetForEdit(int id);
        ServiceResult Add(SkillCreateDto dto);
        ServiceResult Update(SkillUpdateDto dto);
        ServiceResult Delete(int id);
    }

    public interface IExperienceService
    {
        List<ExperienceListDto> GetAll();
        ExperienceUpdateDto? GetForEdit(int id);
        ServiceResult Add(ExperienceCreateDto dto);
        ServiceResult Update(ExperienceUpdateDto dto);
        ServiceResult Delete(int id);
    }

    public interface IMessageService
    {
        List<MessageListDto> GetAll();
        MessageListDto? GetById(int id, bool markAsRead = false);
        int GetUnreadCount();
        ServiceResult Send(MessageCreateDto dto);
        ServiceResult Delete(int id);
    }

    public interface IAuthService
    {
        ServiceResult<AdminUserDto> Login(LoginDto dto);
        ServiceResult ChangePassword(int adminId, ChangePasswordDto dto);
        // Veritabanında hiç admin yoksa ilk admini oluşturur (ilk kurulum için).
        void EnsureDefaultAdmin(string userName, string password);
    }

    public interface IDashboardService
    {
        DashboardSummary GetSummary();
    }

    public record DashboardSummary(int ProjectCount, int CategoryCount, int SkillCount,
                                   int ExperienceCount, int MessageCount, int UnreadMessageCount);
}
