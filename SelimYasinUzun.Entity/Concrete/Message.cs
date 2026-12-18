using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Messages" tablosu. İletişim sayfasından gelen ziyaretçi mesajlarını saklar.
    public class Message : BaseEntity
    {
        public string Name { get; set; } = string.Empty;       // Gönderen adı
        public string Email { get; set; } = string.Empty;      // Gönderen e-posta adresi
        public string Subject { get; set; } = string.Empty;    // Mesaj konusu
        public string Content { get; set; } = string.Empty;    // Mesaj içeriği
        public bool IsRead { get; set; }                       // Admin tarafından okundu mu? (false = Yeni)
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Gönderilme tarihi
    }
}
