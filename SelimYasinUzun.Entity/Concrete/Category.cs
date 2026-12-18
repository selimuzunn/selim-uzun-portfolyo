using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Categories" tablosu. Projeleri gruplamak için kullanılır.
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        // Navigation Property (Gezinme Özelliği):
        // Category (1) -> Project (Çok) bire-çok ilişkisinin "1" tarafıdır.
        // Bir kategoriye ait tüm projelere bu koleksiyon üzerinden erişilir.
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
