using FluentValidation;
using MySite.DTO.Concrete.Category;

namespace MySite.DTO.Validators
{
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori adı boş olamaz.")
                                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir.");
        }
    }

    public class CategoryUpdateDtoValidator : AbstractValidator<CategoryUpdateDto>
    {
        public CategoryUpdateDtoValidator()
        {
            // Ekleme kurallarının hepsi güncellemede de geçerli
            Include(new CategoryCreateDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz kayıt.");
        }
    }
}
