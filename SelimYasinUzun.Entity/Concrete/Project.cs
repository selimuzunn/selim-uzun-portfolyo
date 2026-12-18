using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Projects" tablosu. Portfolyoda sergilenen projeleri tutar.
    public class Project : BaseEntity
    {
        public string Title { get; set; } = string.Empty;        // Proje başlığı
        public string Description { get; set; } = string.Empty;  // Proje açıklaması
        public string ImageUrl { get; set; } = string.Empty;     // Proje kapak görseli yolu
        public string GithubUrl { get; set; } = string.Empty;    // Proje GitHub adresi
        public string Technologies { get; set; } = string.Empty; // Virgülle ayrılmış teknolojiler (Örn: C#, MSSQL)

        // Yabancı Anahtar (Foreign Key): Bu projenin hangi kategoriye ait olduğunu belirler.
        public int CategoryId { get; set; }

        // Navigation Property: Category (1) -> Project (Çok) ilişkisinin "Çok" tarafıdır.
        // EF'de Include(p => p.Category) çağrıldığında ilişkili kategori bilgisi bu alana dolar.
        public Category? Category { get; set; }
    }
}
