using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Auth;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IPasswordHasher _hasher;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<ChangePasswordDto> _changePasswordValidator;

        public AuthService(IRepositoryFactory factory, IPasswordHasher hasher,
                           IValidator<LoginDto> loginValidator,
                           IValidator<ChangePasswordDto> changePasswordValidator)
        {
            _factory = factory;
            _hasher = hasher;
            _loginValidator = loginValidator;
            _changePasswordValidator = changePasswordValidator;
        }

        public ServiceResult<AdminUserDto> Login(LoginDto dto)
        {
            var validation = _loginValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult<AdminUserDto>.Invalid(validation);

            using var repo = _factory.Create<AdminUser>();
            var userName = dto.UserName.Trim();
            var user = repo.Get(u => u.UserName == userName);

            // Kullanıcı yok / şifre yanlış ayrımı bilerek yapılmaz (güvenlik).
            if (user is null || !_hasher.Verify(dto.Password, user.PasswordHash))
                return ServiceResult<AdminUserDto>.Fail("Kullanıcı adı veya şifre hatalı.");

            return ServiceResult<AdminUserDto>.Success(new AdminUserDto { Id = user.Id, UserName = user.UserName });
        }

        public ServiceResult ChangePassword(int adminId, ChangePasswordDto dto)
        {
            var validation = _changePasswordValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<AdminUser>();
            var user = repo.GetById(adminId);
            if (user is null) return ServiceResult.Fail("Kullanıcı bulunamadı.");

            if (!_hasher.Verify(dto.CurrentPassword, user.PasswordHash))
                return ServiceResult.Fail("Mevcut şifre hatalı.");

            user.PasswordHash = _hasher.Hash(dto.NewPassword);
            repo.Update(user);
            return ServiceResult.Success("Şifreniz değiştirildi.");
        }

        public void EnsureDefaultAdmin(string userName, string password)
        {
            using var repo = _factory.Create<AdminUser>();
            if (repo.Count() > 0) return;

            repo.Add(new AdminUser { UserName = userName, PasswordHash = _hasher.Hash(password) });
        }
    }
}
