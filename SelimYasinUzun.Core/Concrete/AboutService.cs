using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // [KATMAN: Core - İş Mantığı (Business Logic)]
    // Hakkımda bilgilerini okuma ve güncelleme işlemlerini yönetir.
    public class AboutService : IAboutService
    {
        // Bağımlılık Enjeksiyonu (Constructor Injection):
        // Somut sınıf (EfRepository) yerine arayüz (IRepository<About>) tutulur.
        // Bu sayede veri erişim teknolojisi değişse bile bu servis kodu değişmez.
        private readonly IRepository<About> _repository;

        // Repository doğrudan yapıcı metot (constructor) ile verilir; Factory deseni kullanılmaz.
        public AboutService(IRepository<About> repository)
        {
            _repository = repository;
        }

        // İlk (ve tek) Hakkımda kaydını veritabanından çekip Entity -> AboutDto dönüşümü (mapping) yapar.
        public AboutDto? Get()
        {
            var entity = _repository.GetAll().FirstOrDefault();
            if (entity == null) return null;

            return new AboutDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Title = entity.Title,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Email = entity.Email,
                Phone = entity.Phone,
                Location = entity.Location,
                GithubUrl = entity.GithubUrl,
                LinkedInUrl = entity.LinkedInUrl
            };
        }

        // Admin panelinden gelen DTO verilerini mevcut Entity üzerine aktarır ve veritabanında günceller.
        public void Update(AboutUpdateDto dto)
        {
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;

            entity.FullName = dto.FullName;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.ImageUrl = dto.ImageUrl;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.Location = dto.Location;
            entity.GithubUrl = dto.GithubUrl;
            entity.LinkedInUrl = dto.LinkedInUrl;

            _repository.Update(entity);
        }
    }
}
