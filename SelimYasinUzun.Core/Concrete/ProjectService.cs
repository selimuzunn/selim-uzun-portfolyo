using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Proje CRUD ve kategoriye göre filtreleme işlemlerini yöneten servis.
    public class ProjectService : IProjectService
    {
        private readonly IRepository<Project> _repository;

        public ProjectService(IRepository<Project> repository)
        {
            _repository = repository;
        }

        // p => p.Category! ifadesiyle her projenin ilişkili Kategori bilgisi de (SQL JOIN) çekilir.
        // OrderByDescending(p => p.Id): En son eklenen projeler en üstte görünür.
        public List<ProjectListDto> GetAll()
        {
            return _repository.GetAll(p => p.Category!)
                .OrderByDescending(p => p.Id)
                .Select(MapToListDto)
                .ToList();
        }

        // Seçilen kategoriye (categoryId) ait projeleri LINQ Where ile filtreler.
        public List<ProjectListDto> GetByCategory(int categoryId)
        {
            return _repository.GetAll(p => p.Category!)
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p => p.Id)
                .Select(MapToListDto)
                .ToList();
        }

        public ProjectListDto? GetDetailById(int id)
        {
            var entity = _repository.GetAll(p => p.Category!).FirstOrDefault(p => p.Id == id);
            return entity == null ? null : MapToListDto(entity);
        }

        public ProjectUpdateDto? GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return null;

            return new ProjectUpdateDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                GithubUrl = entity.GithubUrl,
                Technologies = entity.Technologies,
                CategoryId = entity.CategoryId
            };
        }

        public void Add(ProjectCreateDto dto)
        {
            var entity = new Project
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                ImageUrl = dto.ImageUrl?.Trim() ?? string.Empty,
                GithubUrl = dto.GithubUrl?.Trim() ?? string.Empty,
                Technologies = dto.Technologies?.Trim() ?? string.Empty,
                CategoryId = dto.CategoryId
            };
            _repository.Add(entity);
        }

        public void Update(ProjectUpdateDto dto)
        {
            var entity = _repository.GetById(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title.Trim();
            entity.Description = dto.Description.Trim();
            entity.ImageUrl = dto.ImageUrl?.Trim() ?? string.Empty;
            entity.GithubUrl = dto.GithubUrl?.Trim() ?? string.Empty;
            entity.Technologies = dto.Technologies?.Trim() ?? string.Empty;
            entity.CategoryId = dto.CategoryId;

            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null) return;

            _repository.Delete(entity);
        }

        // Yardımcı (private static) dönüştürme metodu: Project Entity nesnesini ProjectListDto'ya çevirir.
        // Kod tekrarını önlemek için GetAll, GetByCategory ve GetDetailById bu ortak metodu kullanır.
        private static ProjectListDto MapToListDto(Project p)
        {
            return new ProjectListDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                GithubUrl = p.GithubUrl,
                Technologies = p.Technologies,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty
            };
        }
    }
}
