using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Abouts" tablosuna karşılık gelen Entity (Varlık) sınıfı.
    // BaseEntity'den miras (Inheritance) alarak Id özelliğini kazanır.
    public class About : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;    // Ad Soyad
        public string Title { get; set; } = string.Empty;       // Ünvan (Örn: Full-Stack .NET Geliştirici)
        public string Description { get; set; } = string.Empty; // Hakkımda metni
        public string ImageUrl { get; set; } = string.Empty;    // Profil fotoğrafı yolu
        public string Email { get; set; } = string.Empty;       // E-posta adresi
        public string Phone { get; set; } = string.Empty;       // Telefon numarası
        public string Location { get; set; } = string.Empty;    // Şehir / Ülke bilgisi
        public string GithubUrl { get; set; } = string.Empty;   // GitHub profil linki
        public string LinkedInUrl { get; set; } = string.Empty; // LinkedIn profil linki
    }
}
