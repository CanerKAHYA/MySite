using FluentValidation;
using MySite.Core.Abstract;
using MySite.Core.Mapping;
using MySite.Core.Utilities.Results;
using MySite.DTO.Concrete.Message;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class MessageService : IMessageService
    {
        private readonly IRepositoryFactory _factory;
        private readonly IValidator<MessageCreateDto> _validator;

        public MessageService(IRepositoryFactory factory, IValidator<MessageCreateDto> validator)
        {
            _factory = factory;
            _validator = validator;
        }

        public List<MessageListDto> GetAll()
        {
            using var repo = _factory.Create<Message>();
            return repo.GetAll().OrderByDescending(m => m.CreatedDate)
                       .Select(m => m.ToListDto()).ToList();
        }

        public MessageListDto? GetById(int id, bool markAsRead = false)
        {
            using var repo = _factory.Create<Message>();
            var message = repo.GetById(id);
            if (message is null) return null;

            if (markAsRead && !message.IsRead)
            {
                message.IsRead = true;
                repo.Update(message);
            }
            return message.ToListDto();
        }

        public int GetUnreadCount()
        {
            using var repo = _factory.Create<Message>();
            return repo.Count(m => !m.IsRead);
        }

        public ServiceResult Send(MessageCreateDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid) return ServiceResult.Invalid(validation);

            using var repo = _factory.Create<Message>();
            repo.Add(new Message
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Subject = dto.Subject.Trim(),
                Content = dto.Content.Trim(),
                IsRead = false,
                CreatedDate = DateTime.Now
            });
            return ServiceResult.Success("Mesajınız gönderildi. Teşekkürler!");
        }

        public ServiceResult Delete(int id)
        {
            using var repo = _factory.Create<Message>();
            var message = repo.GetById(id);
            if (message is null) return ServiceResult.Fail("Mesaj bulunamadı.");

            repo.Delete(message);
            return ServiceResult.Success("Mesaj silindi.");
        }
    }
}
