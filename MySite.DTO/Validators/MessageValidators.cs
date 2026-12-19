using FluentValidation;
using MySite.DTO.Concrete.Message;

namespace MySite.DTO.Validators
{
    public class MessageCreateDtoValidator : AbstractValidator<MessageCreateDto>
    {
        public MessageCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Adınızı giriniz.")
                                .MaximumLength(100).WithMessage("Ad en fazla 100 karakter olabilir.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta adresinizi giriniz.")
                                 .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                                 .MaximumLength(150);
            RuleFor(x => x.Subject).NotEmpty().WithMessage("Konu boş olamaz.")
                                   .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir.");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Mesaj boş olamaz.")
                                   .MinimumLength(10).WithMessage("Mesaj en az 10 karakter olmalıdır.")
                                   .MaximumLength(3000).WithMessage("Mesaj en fazla 3000 karakter olabilir.");
        }
    }
}
