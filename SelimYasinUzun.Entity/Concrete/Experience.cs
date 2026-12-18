using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Experiences" tablosu. Hem iş deneyimlerini hem de eğitim geçmişini tutar.
    public class Experience : BaseEntity
    {
        public string Company { get; set; } = string.Empty;     // Kurum veya Okul adı
        public string Position { get; set; } = string.Empty;    // Pozisyon veya Bölüm adı
        public string Description { get; set; } = string.Empty; // Yapılan çalışmalar / detay
        public string StartDate { get; set; } = string.Empty;   // Başlangıç tarihi (metin olarak)
        public string EndDate { get; set; } = string.Empty;     // Bitiş tarihi veya "Devam Ediyor"
        // true ise Eğitim, false ise İş Deneyimi olarak ayrılır (tek tabloda iki tür kayıt).
        public bool IsEducation { get; set; }
    }
}
