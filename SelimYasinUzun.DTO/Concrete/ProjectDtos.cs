using SelimYasinUzun.DTO.Abstract;

namespace SelimYasinUzun.DTO.Concrete
{
    // Listeleme DTO'su: Ekranda gösterilecek verileri taşır (CategoryName gibi ilişkili tablo bilgisini de içerir).
    public class ProjectListDto : IDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string Technologies { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // Ekleme DTO'su: Yeni kayıt eklerken Id veritabanı tarafından otomatik üretileceği için burada Id yoktur.
    public class ProjectCreateDto : IDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string Technologies { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }

    // Güncelleme DTO'su: Hangi kaydın güncelleneceğini bilmek için Id alanını zorunlu olarak taşır.
    public class ProjectUpdateDto : IDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string Technologies { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
