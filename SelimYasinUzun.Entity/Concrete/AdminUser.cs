using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "AdminUsers" tablosuna karşılık gelir; yönetim paneli giriş bilgilerini tutar.
    public class AdminUser : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;     // Giriş kullanıcı adı
        // Güvenlik: Şifre veritabanında asla düz metin saklanmaz; SHA-256 özeti (hash) tutulur.
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;     // Yöneticinin adı soyadı
    }
}
