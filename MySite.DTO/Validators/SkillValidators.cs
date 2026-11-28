using FluentValidation;
using MySite.DTO.Concrete.Skill;

namespace MySite.DTO.Validators
{
    public class SkillCreateDtoValidator : AbstractValidator<SkillCreateDto>
    {
        public SkillCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Yetenek adı boş olamaz.")
                                .MaximumLength(50).WithMessage("Yetenek adı en fazla 50 karakter olabilir.");
            RuleFor(x => x.Level).InclusiveBetween(0, 100).WithMessage("Seviye 0 ile 100 arasında olmalıdır.");
        }
    }

    public class SkillUpdateDtoValidator : AbstractValidator<SkillUpdateDto>
    {
        public SkillUpdateDtoValidator()
        {
            Include(new SkillCreateDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz kayıt.");
        }
    }
}
