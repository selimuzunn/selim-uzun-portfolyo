using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Eğitim ve iş deneyimi kayıtlarının CRUD işlemlerini yöneten iş katmanı servisi.
    public class ExperienceService : IExperienceService
    {
        private readonly IRepository<Experience> _repository;

        public ExperienceService(IRepository<Experience> repository)
        {
            _repository = repository;
        }

        public List<ExperienceListDto> GetAll()
        {
            return _repository.GetAll()
                .OrderByDescending(e => e.Id)
                .Select(e => new ExperienceListDto
                {
                    Id = e.Id,
                    Company = e.Company,
                    Position = e.Position,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    IsEducation = e.IsEducation
                })
                .ToList();
        }

        public ExperienceUpdateDto? GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;

            return new ExperienceUpdateDto
            {
                Id = entity.Id,
                Company = entity.Company,
                Position = entity.Position,
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                IsEducation = entity.IsEducation
            };
        }

        public void Add(ExperienceCreateDto dto)
        {
            var entity = new Experience
            {
                Company = dto.Company.Trim(),
                Position = dto.Position.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                StartDate = dto.StartDate.Trim(),
                EndDate = dto.EndDate.Trim(),
                IsEducation = dto.IsEducation
            };
            _repository.Add(entity);
        }

        public void Update(ExperienceUpdateDto dto)
        {
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;

            entity.Company = dto.Company.Trim();
            entity.Position = dto.Position.Trim();
            entity.Description = dto.Description?.Trim() ?? string.Empty;
            entity.StartDate = dto.StartDate.Trim();
            entity.EndDate = dto.EndDate.Trim();
            entity.IsEducation = dto.IsEducation;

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
