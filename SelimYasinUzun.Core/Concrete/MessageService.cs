using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Ziyaretçilerden gelen iletişim mesajlarını yöneten iş katmanı servisi.
    public class MessageService : IMessageService
    {
        private readonly IRepository<Message> _repository;

        public MessageService(IRepository<Message> repository)
        {
            _repository = repository;
        }

        public List<MessageListDto> GetAll()
        {
            return _repository.GetAll()
                .OrderByDescending(m => m.CreatedDate)
                .Select(m => new MessageListDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email,
                    Subject = m.Subject,
                    Content = m.Content,
                    IsRead = m.IsRead,
                    CreatedDate = m.CreatedDate
                })
                .ToList();
        }

        public MessageListDto? GetById(int id)
        {
            var m = _repository.GetById(id);
            if (m == null) return null;

            return new MessageListDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Subject = m.Subject,
                Content = m.Content,
                IsRead = m.IsRead,
                CreatedDate = m.CreatedDate
            };
        }

        // Okunmamış (IsRead == false) mesaj sayısını döndürür; Admin Dashboard'daki kırmızı sayaçta kullanılır.
        public int GetUnreadCount()
        {
            return _repository.GetAll().Count(m => !m.IsRead);
        }

        public void Add(MessageCreateDto dto)
        {
            var entity = new Message
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Subject = dto.Subject.Trim(),
                Content = dto.Content.Trim(),
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            _repository.Add(entity);
        }

        // Admin mesaj detayını açtığında mesajı "Okundu" (IsRead = true) olarak işaretler.
        public void MarkAsRead(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null || entity.IsRead) return;

            entity.IsRead = true;
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return;

            _repository.Delete(entity);
        }
    }
}
