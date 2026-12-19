using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Experience;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class ExperienceService : IExperienceService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<ExperienceCreateDto> _createValidator;
        private readonly IValidator<ExperienceUpdateDto> _updateValidator;

        public ExperienceService(IRepositoryFactory factory,
                                 IValidator<ExperienceCreateDto> createValidator,
                                 IValidator<ExperienceUpdateDto> updateValidator)
        {
            _factory = factory;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public List<ExperienceListDto> GetAll()
        {
            using var repo = _factory.Create<Experience>();
            // Devam edenler (EndDate boş) en üstte, sonra en yeni başlangıç tarihine göre
            return repo.GetAll()
                       .OrderBy(e => e.EndDate.HasValue)
                       .ThenByDescending(e => e.StartDate)
                       .Select(e => e.ToListDto())
                       .ToList();
        }

        public ExperienceUpdateDto? GetForEdit(int id)
        {
            using var repo = _factory.Create<Experience>();
            return repo.GetById(id)?.ToUpdateDto();
        }

        public ServiceResult Add(ExperienceCreateDto dto)
        {
            var validation = _createValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Experience>();
            var experience = new Experience();
            dto.MapTo(experience);
            repo.Add(experience);
            return ServiceResult.Success("Deneyim eklendi.");
        }

        public ServiceResult Update(ExperienceUpdateDto dto)
        {
            var validation = _updateValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Experience>();
            var experience = repo.GetById(dto.Id);
            if (experience is null) return ServiceResult.Fail("Deneyim bulunamadı.");

            dto.MapTo(experience);
            repo.Update(experience);
            return ServiceResult.Success("Deneyim güncellendi.");
        }

        public ServiceResult Delete(int id)
        {
            using var repo = _factory.Create<Experience>();
            var experience = repo.GetById(id);
            if (experience is null) return ServiceResult.Fail("Deneyim bulunamadı.");

            repo.Delete(experience);
            return ServiceResult.Success("Deneyim silindi.");
        }
    }
}
