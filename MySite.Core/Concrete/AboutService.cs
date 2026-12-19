using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.About;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class AboutService : IAboutService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<AboutDto> _validator;

        public AboutService(IRepositoryFactory factory, IValidator<AboutDto> validator)
        {
            _factory = factory;
            _validator = validator;
        }

        public AboutDto Get()
        {
            // using: blok bitince repo.Dispose() otomatik çağrılır ve veritabanı bağlantısı kapanır.
            using var repo = _factory.Create<About>();
            var about = repo.GetAll().FirstOrDefault();
            return about?.ToDto() ?? new AboutDto();
        }

        public ServiceResult Update(AboutDto dto)
        {
            // Doğrulama try-catch ile değil, işlemden ÖNCE FluentValidation ile yapılır.
            var validation = _validator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<About>();
            var about = repo.GetAll().FirstOrDefault();
            if (about is null)
            {
                about = new About();
                dto.MapTo(about);
                repo.Add(about);
            }
            else
            {
                dto.MapTo(about);
                repo.Update(about);
            }
            return ServiceResult.Success("Hakkımda bilgileri güncellendi.");
        }
    }
}
