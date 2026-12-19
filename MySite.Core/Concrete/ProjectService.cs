using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Project;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class ProjectService : IProjectService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<ProjectCreateDto> _createValidator;
        private readonly IValidator<ProjectUpdateDto> _updateValidator;

        public ProjectService(IRepositoryFactory factory,
                              IValidator<ProjectCreateDto> createValidator,
                              IValidator<ProjectUpdateDto> updateValidator)
        {
            _factory = factory;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public List<ProjectListDto> GetAll(int? categoryId = null)
        {
            using var repo = _factory.CreateProjectRepository();
            return repo.GetAllWithCategory(categoryId)
                       .OrderByDescending(p => p.CreatedDate)
                       .Select(p => p.ToListDto())
                       .ToList();
        }

        public ProjectListDto? GetById(int id)
        {
            using var repo = _factory.CreateProjectRepository();
            return repo.GetByIdWithCategory(id)?.ToListDto();
        }

        public ProjectUpdateDto? GetForEdit(int id)
        {
            using var repo = _factory.CreateProjectRepository();
            return repo.GetById(id)?.ToUpdateDto();
        }

        public ServiceResult Add(ProjectCreateDto dto)
        {
            var validation = _createValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            if (!CategoryExists(dto.CategoryId))
                return ServiceResult.Fail("Seçilen kategori bulunamadı.");

            using var repo = _factory.CreateProjectRepository();
            var project = new Project { CreatedDate = DateTime.Now };
            dto.MapTo(project);
            repo.Add(project);
            return ServiceResult.Success("Proje eklendi.");
        }

        public ServiceResult Update(ProjectUpdateDto dto)
        {
            var validation = _updateValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            if (!CategoryExists(dto.CategoryId))
                return ServiceResult.Fail("Seçilen kategori bulunamadı.");

            using var repo = _factory.CreateProjectRepository();
            var project = repo.GetById(dto.Id);
            if (project is null) return ServiceResult.Fail("Proje bulunamadı.");

            dto.MapTo(project);
            repo.Update(project);
            return ServiceResult.Success("Proje güncellendi.");
        }

        public ServiceResult Delete(int id)
        {
            using var repo = _factory.CreateProjectRepository();
            var project = repo.GetById(id);
            if (project is null) return ServiceResult.Fail("Proje bulunamadı.");

            repo.Delete(project);
            return ServiceResult.Success("Proje silindi.");
        }

        private bool CategoryExists(int categoryId)
        {
            using var categoryRepo = _factory.Create<Category>();
            return categoryRepo.Any(c => c.Id == categoryId);
        }
    }
}
