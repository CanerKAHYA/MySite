using FluentValidation;
using MySite.DTO.Concrete.About;

namespace MySite.DTO.Validators
{
    public class AboutDtoValidator : AbstractValidator<AboutDto>
    {
        public AboutDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad soyad boş olamaz.")
                                    .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Unvan boş olamaz.")
                                 .MaximumLength(100).WithMessage("Unvan en fazla 100 karakter olabilir.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz.")
                                       .MinimumLength(20).WithMessage("Açıklama en az 20 karakter olmalıdır.")
                                       .MaximumLength(4000).WithMessage("Açıklama en fazla 4000 karakter olabilir.");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta giriniz.")
                                 .MaximumLength(150)
                                 .When(x => !string.IsNullOrWhiteSpace(x.Email));
            RuleFor(x => x.Phone).MaximumLength(30).WithMessage("Telefon en fazla 30 karakter olabilir.");
            RuleFor(x => x.Location).MaximumLength(100).WithMessage("Konum en fazla 100 karakter olabilir.");
            RuleFor(x => x.ImageUrl).OptionalUrl("Fotoğraf adresi");
            RuleFor(x => x.GithubUrl).OptionalUrl("GitHub adresi");
            RuleFor(x => x.LinkedinUrl).OptionalUrl("LinkedIn adresi");
        }
    }
}
