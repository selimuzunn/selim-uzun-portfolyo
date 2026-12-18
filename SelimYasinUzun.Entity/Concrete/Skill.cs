using SelimYasinUzun.Entity.Abstract;

namespace SelimYasinUzun.Entity.Concrete
{
    // Veritabanındaki "Skills" tablosu. Teknik yetenekleri ve yüzdelik seviyelerini tutar.
    public class Skill : BaseEntity
    {
        public string Name { get; set; } = string.Empty;     // Yetenek adı (Örn: C#, MSSQL)
        public int Level { get; set; }                       // Yetkinlik seviyesi (0 - 100 arası)
        public string Category { get; set; } = string.Empty; // Yetenek grubu (Backend, Frontend, Veritabanı vb.)
    }
}
