using FluentValidation;
using MySite.DTO.Concrete.Experience;

namespace MySite.DTO.Validators
{
    public class ExperienceCreateDtoValidator : AbstractValidator<ExperienceCreateDto>
    {
        public ExperienceCreateDtoValidator()
        {
            RuleFor(x => x.Company).NotEmpty().WithMessage("Kurum adı boş olamaz.")
                                   .MaximumLength(100).WithMessage("Kurum adı en fazla 100 karakter olabilir.");
            RuleFor(x => x.Position).NotEmpty().WithMessage("Pozisyon boş olamaz.")
                                    .MaximumLength(100).WithMessage("Pozisyon en fazla 100 karakter olabilir.");
            RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Başlangıç tarihi giriniz.")
                                     .LessThanOrEqualTo(_ => DateTime.Today).WithMessage("Başlangıç tarihi gelecekte olamaz.");
            RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
                                   .WithMessage("Bitiş tarihi başlangıç tarihinden önce olamaz.")
                                   .When(x => x.EndDate.HasValue);
        }
    }

    public class ExperienceUpdateDtoValidator : AbstractValidator<ExperienceUpdateDto>
    {
        public ExperienceUpdateDtoValidator()
        {
            Include(new ExperienceCreateDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz kayıt.");
        }
    }
}
