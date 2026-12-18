using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Kategori işlemlerini (listeleme, ekleme, güncelleme, güvenli silme) yöneten iş katmanı servisi.
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<Project> _projectRepo;

        // İki repository birden enjekte edilir çünkü bir kategoriyi silmeden önce ona bağlı proje var mı kontrol edilir.
        public CategoryService(IRepository<Category> categoryRepo, IRepository<Project> projectRepo)
        {
            _categoryRepo = categoryRepo;
            _projectRepo = projectRepo;
        }

        // GetAll(c => c.Projects): İlişkili projeleri de (Eager Loading / JOIN) çekerek her kategorideki proje sayısını hesaplar.
        public List<CategoryListDto> GetAll()
        {
            var categories = _categoryRepo.GetAll(c => c.Projects);
            return categories.Select(c => new CategoryListDto
            {
                Id = c.Id,
                Name = c.Name,
                ProjectCount = c.Projects.Count
            }).ToList();
        }

        public CategoryUpdateDto? GetById(int id)
        {
            var entity = _categoryRepo.GetById(id);
            if (entity == null) return null;

            return new CategoryUpdateDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public void Add(CategoryCreateDto dto)
        {
            var entity = new Category
            {
                Name = dto.Name.Trim()
            };
            _categoryRepo.Add(entity);
        }

        public void Update(CategoryUpdateDto dto)
        {
            var entity = _categoryRepo.GetById(dto.Id);
            if (entity == null) return;

            entity.Name = dto.Name.Trim();
            _categoryRepo.Update(entity);
        }

        // İŞ KURALI (Veri Bütünlüğü / Referential Integrity):
        // Eğer bu kategoriye bağlı en az bir proje varsa silme engellenir ve false döner.
        // Böylece veritabanında kategorisiz (yetim) proje kalması ve Foreign Key hatası önlenir.
        public bool Delete(int id)
        {
            // Kategoriye bağlı proje varsa silmeye izin verme (bütünlüğü koru)
            bool hasProjects = _projectRepo.GetAll().Any(p => p.CategoryId == id);
            if (hasProjects) return false;

            var entity = _categoryRepo.GetById(id);
            if (entity == null) return false;

            _categoryRepo.Delete(entity);
            return true;
        }
    }
}
