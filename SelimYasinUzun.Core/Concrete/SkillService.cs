using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Teknik yetenek kayıtlarını yöneten servis. Listelerken seviyeye (Level) göre büyükten küçüğe sıralar.
    public class SkillService : ISkillService
    {
        private readonly IRepository<Skill> _repository;

        public SkillService(IRepository<Skill> repository)
        {
            _repository = repository;
        }

        public List<SkillListDto> GetAll()
        {
            return _repository.GetAll()
                .OrderByDescending(s => s.Level)
                .Select(s => new SkillListDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Level = s.Level,
                    Category = s.Category
                })
                .ToList();
        }

        public SkillUpdateDto? GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;

            return new SkillUpdateDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Level = entity.Level,
                Category = entity.Category
            };
        }

        public void Add(SkillCreateDto dto)
        {
            var entity = new Skill
            {
                Name = dto.Name.Trim(),
                Level = dto.Level,
                Category = dto.Category.Trim()
            };
            _repository.Add(entity);
        }

        public void Update(SkillUpdateDto dto)
        {
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;

            entity.Name = dto.Name.Trim();
            entity.Level = dto.Level;
            entity.Category = dto.Category.Trim();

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
