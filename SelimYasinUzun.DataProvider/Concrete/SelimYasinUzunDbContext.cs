using System.Data.Entity;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.DataProvider.Concrete
{
    // [KATMAN: DataProvider - Entity Framework 6 DbContext]
    // Uygulama ile MSSQL veritabanı arasındaki köprüdür.
    // Veritabanı bağlantısını açar, C# LINQ sorgularını SQL'e çevirir ve değişiklikleri kaydeder.
    public class SelimYasinUzunDbContext : DbContext
    {
        // "name=DefaultConnection": Bağlantı cümlesi (ConnectionString) SelimYasinUzun.UI/Web.config dosyasından okunur.
        public SelimYasinUzunDbContext() : base("name=DefaultConnection")
        {
            // LazyLoading (Tembel Yükleme) kapatılır: İlişkili tabloların kontrolsüzce ekstra SQL sorgusu
            // üretmesi (N+1 problemi) önlenir; ilişkili veriler ihtiyaç halinde Include() ile bilinçli çekilir.
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        // DbSet<T> özellikleri: Her biri veritabanında aynı isimle bir tabloya karşılık gelir.
        public DbSet<About> Abouts { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Project> Projects { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<Experience> Experiences { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<AdminUser> AdminUsers { get; set; } = null!;

        // Fluent API: Tablo ilişkilerini (Foreign Key) ve sütun kısıtlamalarını (MaxLength, Required) tanımlar.
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bire-Çok (1-N) İlişki Tanımı:
            // Her projenin zorunlu bir kategorisi vardır (HasRequired),
            // bir kategorinin birden fazla projesi olabilir (WithMany),
            // yabancı anahtar Project.CategoryId sütunudur (HasForeignKey).
            // WillCascadeOnDelete(false): Bir kategori silinirse ona bağlı projelerin yanlışlıkla silinmesini engeller.
            modelBuilder.Entity<Project>()
                .HasRequired(p => p.Category!)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.CategoryId)
                .WillCascadeOnDelete(false);

            // Sütun kısıtlamaları (NOT NULL ve NVARCHAR(n) uzunlukları)
            modelBuilder.Entity<About>().Property(a => a.FullName).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<About>().Property(a => a.Title).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Category>().Property(c => c.Name).HasMaxLength(60).IsRequired();
            modelBuilder.Entity<Project>().Property(p => p.Title).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Skill>().Property(s => s.Name).HasMaxLength(60).IsRequired();
            modelBuilder.Entity<Experience>().Property(e => e.Company).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Experience>().Property(e => e.Position).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Message>().Property(m => m.Name).HasMaxLength(80).IsRequired();
            modelBuilder.Entity<Message>().Property(m => m.Email).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Message>().Property(m => m.Subject).HasMaxLength(120).IsRequired();
            // MSSQL'de geniş tarih aralığı ve hassasiyet için datetime2 sütun tipi kullanılır.
            modelBuilder.Entity<Message>().Property(m => m.CreatedDate).HasColumnType("datetime2");
            modelBuilder.Entity<AdminUser>().Property(u => u.UserName).HasMaxLength(50).IsRequired();
        }
    }
}
