using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Category;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<CategoryCreateDto> _createValidator;
        private readonly IValidator<CategoryUpdateDto> _updateValidator;

        public CategoryService(IRepositoryFactory factory,
                               IValidator<CategoryCreateDto> createValidator,
                               IValidator<CategoryUpdateDto> updateValidator)
        {
            _factory = factory;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public List<CategoryListDto> GetAll()
        {
            using var categoryRepo = _factory.Create<Category>();
            using var projectRepo = _factory.CreateProjectRepository();

            var counts = projectRepo.GetAll()
                                    .GroupBy(p => p.CategoryId)
                                    .ToDictionary(g => g.Key, g => g.Count());

            return categoryRepo.GetAll()
                               .OrderBy(c => c.Name)
                               .Select(c => new CategoryListDto
                               {
                                   Id = c.Id,
                                   Name = c.Name,
                                   ProjectCount = counts.GetValueOrDefault(c.Id)
                               })
                               .ToList();
        }

        public CategoryUpdateDto? GetForEdit(int id)
        {
            using var repo = _factory.Create<Category>();
            return repo.GetById(id)?.ToUpdateDto();
        }

        public ServiceResult Add(CategoryCreateDto dto)
        {
            var validation = _createValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Category>();
            var name = dto.Name.Trim();
            if (repo.Any(c => c.Name == name))
                return ServiceResult.Fail("Bu isimde bir kategori zaten var.");

            var category = new Category();
            dto.MapTo(category);
            repo.Add(category);
            return ServiceResult.Success("Kategori eklendi.");
        }

        public ServiceResult Update(CategoryUpdateDto dto)
        {
            var validation = _updateValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Category>();
            var category = repo.GetById(dto.Id);
            if (category is null) return ServiceResult.Fail("Kategori bulunamadı.");

            var name = dto.Name.Trim();
            if (repo.Any(c => c.Name == name && c.Id != dto.Id))
                return ServiceResult.Fail("Bu isimde bir kategori zaten var.");

            dto.MapTo(category);
            repo.Update(category);
            return ServiceResult.Success("Kategori güncellendi.");
        }

        public ServiceResult Delete(int id)
        {
            using var repo = _factory.Create<Category>();
            using var projectRepo = _factory.CreateProjectRepository();

            var category = repo.GetById(id);
            if (category is null) return ServiceResult.Fail("Kategori bulunamadı.");

            // İş kuralı: içinde proje olan kategori silinemez (foreign key bütünlüğü).
            if (projectRepo.Any(p => p.CategoryId == id))
                return ServiceResult.Fail("Bu kategoriye bağlı projeler var. Önce projeleri silin veya taşıyın.");

            repo.Delete(category);
            return ServiceResult.Success("Kategori silindi.");
        }
    }
}
