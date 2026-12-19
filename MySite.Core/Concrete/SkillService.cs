using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Skill;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class SkillService : ISkillService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<SkillCreateDto> _createValidator;
        private readonly IValidator<SkillUpdateDto> _updateValidator;

        public SkillService(IRepositoryFactory factory,
                            IValidator<SkillCreateDto> createValidator,
                            IValidator<SkillUpdateDto> updateValidator)
        {
            _factory = factory;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public List<SkillListDto> GetAll()
        {
            using var repo = _factory.Create<Skill>();
            return repo.GetAll().OrderByDescending(s => s.Level).ThenBy(s => s.Name)
                       .Select(s => s.ToListDto()).ToList();
        }

        public SkillUpdateDto? GetForEdit(int id)
        {
            using var repo = _factory.Create<Skill>();
            return repo.GetById(id)?.ToUpdateDto();
        }

        public ServiceResult Add(SkillCreateDto dto)
        {
            var validation = _createValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Skill>();
            var name = dto.Name.Trim();
            if (repo.Any(s => s.Name == name))
                return ServiceResult.Fail("Bu yetenek zaten ekli.");

            var skill = new Skill();
            dto.MapTo(skill);
            repo.Add(skill);
            return ServiceResult.Success("Yetenek eklendi.");
        }

        public ServiceResult Update(SkillUpdateDto dto)
        {
            var validation = _updateValidator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Skill>();
            var skill = repo.GetById(dto.Id);
            if (skill is null) return ServiceResult.Fail("Yetenek bulunamadı.");

            var name = dto.Name.Trim();
            if (repo.Any(s => s.Name == name && s.Id != dto.Id))
                return ServiceResult.Fail("Bu yetenek zaten ekli.");

            dto.MapTo(skill);
            repo.Update(skill);
            return ServiceResult.Success("Yetenek güncellendi.");
        }

        public ServiceResult Delete(int id)
        {
            using var repo = _factory.Create<Skill>();
            var skill = repo.GetById(id);
            if (skill is null) return ServiceResult.Fail("Yetenek bulunamadı.");

            repo.Delete(skill);
            return ServiceResult.Success("Yetenek silindi.");
        }
    }
}
