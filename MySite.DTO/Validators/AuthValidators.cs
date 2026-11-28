using FluentValidation;
using MySite.DTO.Concrete.Auth;

namespace MySite.DTO.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Kullanıcı adı boş olamaz.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş olamaz.");
        }
    }

    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Mevcut şifrenizi giriniz.");
            RuleFor(x => x.NewPassword).NotEmpty().WithMessage("Yeni şifre boş olamaz.")
                                       .MinimumLength(6).WithMessage("Yeni şifre en az 6 karakter olmalıdır.")
                                       .NotEqual(x => x.CurrentPassword).WithMessage("Yeni şifre eskisiyle aynı olamaz.");
            RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithMessage("Şifreler eşleşmiyor.");
        }
    }
}
