using FluentValidation;
using MySite.DTO.Concrete.Project;

namespace MySite.DTO.Validators
{
    public class ProjectCreateDtoValidator : AbstractValidator<ProjectCreateDto>
    {
        public ProjectCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık boş olamaz.")
                                 .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz.")
                                       .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
                                       .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");
            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Kategori seçiniz.");
            RuleFor(x => x.ImageUrl).OptionalUrl("Görsel adresi");
            RuleFor(x => x.GithubUrl).OptionalUrl("GitHub adresi");
            RuleFor(x => x.LiveUrl).OptionalUrl("Canlı demo adresi");
        }
    }

    public class ProjectUpdateDtoValidator : AbstractValidator<ProjectUpdateDto>
    {
        public ProjectUpdateDtoValidator()
        {
            Include(new ProjectCreateDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz kayıt.");
        }
    }
}
