using MySite.Core.Concrete;
using MySite.DataProvider.Abstract;
using MySite.Entity.Concrete;

namespace MySite.DataProvider.Concrete
{
    // [VERİTABANI BAŞLATICI (Database Initializer / Seed)]
    // Uygulama ilk açıldığında (Global.asax -> Application_Start) bir kez çalışır.
    // Veritabanı yoksa otomatik oluşturur ve tablolar boşsa örnek (başlangıç) verilerini ekler.
    public class DbInitializer : IDbInitializer
    {
        private readonly MySiteDbContext _context;

        public DbInitializer(MySiteDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            // Code-First yaklaşımı: Veritabanı MSSQL üzerinde yoksa Entity sınıflarına göre tabloları otomatik oluşturur.
            _context.Database.CreateIfNotExists();

            // Her tablo için ayrı seed metodu çağrılır; tablo zaten doluysa (Any() == true) tekrar kayıt eklemez.
            SeedAdminUser();
            SeedAbout();
            SeedCategoriesAndProjects();
            SeedSkills();
            SeedExperiences();
            SeedMessages();
        }

        private void SeedAdminUser()
        {
            if (_context.AdminUsers.Any()) return;

            _context.AdminUsers.Add(new AdminUser
            {
                UserName = "admin",
                PasswordHash = AdminUserService.ComputeSha256("Selim2026!"),
                FullName = "Selim Yasin Uzun"
            });
            _context.SaveChanges();
        }

        private void SeedAbout()
        {
            if (_context.Abouts.Any()) return;

            _context.Abouts.Add(new About
            {
                FullName = "Selim Yasin Uzun",
                Title = "Full-Stack .NET & Web Geliştirici",
                Description = "Merhaba, ben Selim Yasin Uzun. Nesne Tabanlı Programlama, Clean Architecture ve ASP.NET Web Forms (ASPX) mimarileri üzerine odaklanan bir yazılım geliştiricisiyim. MSSQL veritabanı tasarımı, katmanlı mimari, modern web arayüzleri ve sürdürülebilir backend sistemleri geliştiriyorum. Temiz kod yazmayı, tasarım desenlerini (Repository) gerçek projelerde uygulamayı ve kullanıcı dostu ürünler üretmeyi hedefliyorum.",
                ImageUrl = "/images/selim-avatar.svg",
                Email = "selimyasinu@gmail.com",
                Phone = "05355935786",
                Location = "İzmir, Türkiye",
                GithubUrl = "https://github.com/selimyasinuzun",
                LinkedInUrl = "https://linkedin.com/in/selimyasinuzun"
            });
            _context.SaveChanges();
        }

        private void SeedCategoriesAndProjects()
        {
            if (!_context.Categories.Any())
            {
                var webCat = new Category { Name = "Web Geliştirme" };
                var desktopCat = new Category { Name = "Masaüstü & Otomasyon" };
                var apiCat = new Category { Name = "API & Veritabanı" };
                var mobileCat = new Category { Name = "Mobil Uygulama" };

                _context.Categories.AddRange(new[] { webCat, desktopCat, apiCat, mobileCat });
                _context.SaveChanges();

                _context.Projects.AddRange(new[]
                    {
                    new Project
                    {
                        Title = "Kişisel Portfolyo ve Yönetim Paneli (CMS)",
                        Description = "Clean Architecture ve katmanlı mimari (Entity, DTO, Core, DataProvider, UI) kullanılarak geliştirilen, MSSQL veritabanlı dinamik portfolyo ve admin paneli projesi. Repository deseni ile FluentValidation doğrulaması içerir.",
                        ImageUrl = "/images/project-portfolio.svg",
                        GithubUrl = "https://github.com/selimyasinuzun/MySite-Portfolio",
                        Technologies = "ASP.NET Web Forms (ASPX), C#, MSSQL, Entity Framework 6, FluentValidation",
                        CategoryId = webCat.Id
                    },
                    new Project
                    {
                        Title = "Akıllı Kütüphane ve Ödünç Takip Otomasyonu",
                        Description = "Üniversite ve okul kütüphaneleri için kitap, üye, ödünç alma ve gecikme cezası takibini sağlayan masaüstü ve veri tabanı yönetim sistemi.",
                        ImageUrl = "/images/project-library.svg",
                        GithubUrl = "https://github.com/selimyasinuzun/LibraryAutomation",
                        Technologies = "C#, WinForms, MSSQL, ADO.NET, Stored Procedures",
                        CategoryId = desktopCat.Id
                    },
                    new Project
                    {
                        Title = "Stok ve Sipariş Yönetimi REST API",
                        Description = "Küçük ve orta ölçekli işletmelerin ürün stoklarını, tedarikçi hareketlerini ve sipariş süreçlerini takip edebileceği katmanlı RESTful servis altyapısı.",
                        ImageUrl = "/images/project-api.svg",
                        GithubUrl = "https://github.com/selimyasinuzun/InventoryRestApi",
                        Technologies = ".NET Core Web API, MSSQL, Repository Pattern, Swagger",
                        CategoryId = apiCat.Id
                    },
                    new Project
                    {
                        Title = "Öğrenci Ders ve Not Takip Uygulaması",
                        Description = "Öğrencilerin dönemlik ders programlarını, devamsızlık durumlarını ve vize-final ortalamalarını anlık hesaplayabildiği çapraz platform mobil uygulama.",
                        ImageUrl = "/images/project-mobile.svg",
                        GithubUrl = "https://github.com/selimyasinuzun/CampusTracker",
                        Technologies = ".NET MAUI, C#, SQLite, MVVM",
                        CategoryId = mobileCat.Id
                    }
                });
                _context.SaveChanges();
            }

            // İstenen özel projelerin mevcut veritabanında da eksiksiz yer almasını sağla
            var webCategoryId = _context.Categories.FirstOrDefault(c => c.Name == "Web Geliştirme")?.Id
                ?? _context.Categories.First().Id;
            var automationCategoryId = _context.Categories.FirstOrDefault(c => c.Name == "Masaüstü & Otomasyon")?.Id
                ?? webCategoryId;

            if (!_context.Projects.Any(p => p.Title.Contains("Alumistok")))
            {
                _context.Projects.Add(new Project
                {
                    Title = "Alumistok – Alüminyum Atık Dönüştürme Projesi",
                    Description = "Endüstriyel ve evsel alüminyum atıkların toplanması, ayrıştırılması, geri dönüşüm süreçlerinin izlenmesi ve hammadde stok takibinin yapılmasını sağlayan sürdürülebilir dönüşüm takip sistemi.",
                    ImageUrl = "/images/project-alumistok.svg",
                    GithubUrl = "https://github.com/selimyasinuzun/Alumistok",
                    Technologies = "C#, ASP.NET Core MVC, MSSQL, Entity Framework Core, Raporlama",
                    CategoryId = automationCategoryId
                });
            }

            if (!_context.Projects.Any(p => p.Title.Contains("Suyum Güvende")))
            {
                _context.Projects.Add(new Project
                {
                    Title = "Suyum Güvende – Su Kaçağı Takip Sitesi",
                    Description = "Bina ve tesisat hatlarındaki olağan dışı su tüketimini ve olası su kaçaklarını anlık olarak izleyen, bölge bazlı uyarı ve müdahale geçmişi sunan web takip platformu.",
                    ImageUrl = "/images/project-suyumguvende.svg",
                    GithubUrl = "https://github.com/selimyasinuzun/SuyumGuvende",
                    Technologies = "ASP.NET Core MVC, C#, MSSQL, Bootstrap 5, Sensör Takip Modülü",
                    CategoryId = webCategoryId
                });
            }

            _context.SaveChanges();
        }

        private void SeedSkills()
        {
            if (_context.Skills.Any()) return;

            _context.Skills.AddRange(new[]
                {
                new Skill { Name = "C# & Nesne Tabanlı Programlama", Level = 90, Category = "Backend" },
                new Skill { Name = "ASP.NET Web Forms (ASPX)", Level = 85, Category = "Backend" },
                new Skill { Name = "MSSQL & T-SQL", Level = 84, Category = "Veritabanı" },
                new Skill { Name = "Entity Framework 6", Level = 82, Category = "Veritabanı" },
                new Skill { Name = "Clean Architecture & Design Patterns", Level = 80, Category = "Mimari" },
                new Skill { Name = "HTML5, CSS3 & Bootstrap 5", Level = 88, Category = "Frontend" },
                new Skill { Name = "JavaScript (ES6+)", Level = 75, Category = "Frontend" },
                new Skill { Name = "Git & GitHub", Level = 80, Category = "Araçlar" }
            });
            _context.SaveChanges();
        }

        private void SeedExperiences()
        {
            if (_context.Experiences.Any()) return;

            _context.Experiences.AddRange(new[]
                {
                new Experience
                {
                    Company = "Manisa Celal Bayar Üniversitesi",
                    Position = "Bilgisayar Programcılığı / Yazılım Mühendisliği",
                    Description = "Nesne Tabanlı Programlama, Veri Tabanı Yönetim Sistemleri (MSSQL), Web Programlama ve Yazılım Mimarileri dersleri kapsamında uygulamalı projeler geliştirildi.",
                    StartDate = "Eylül 2024",
                    EndDate = "Devam Ediyor",
                    IsEducation = true
                },
                new Experience
                {
                    Company = "TeknoYazılım A.Ş.",
                    Position = "Yazılım Geliştirme Stajyeri (.NET)",
                    Description = "ASP.NET Core MVC ve Entity Framework Core tabanlı iç yönetim panellerinde CRUD modülleri, DTO yapıları ve MSSQL raporlama sorguları üzerinde çalışıldı.",
                    StartDate = "Haziran 2026",
                    EndDate = "Eylül 2026",
                    IsEducation = false
                },
                new Experience
                {
                    Company = "Serbest Çalışma (Freelance)",
                    Position = "Web & Otomasyon Geliştirici",
                    Description = "Yerel işletmeler için kurumsal tanıtım siteleri, iletişim formları ve masaüstü stok takip çözümleri geliştirildi.",
                    StartDate = "Ocak 2026",
                    EndDate = "Devam Ediyor",
                    IsEducation = false
                }
            });
            _context.SaveChanges();
        }

        private void SeedMessages()
        {
            if (_context.Messages.Any()) return;

            _context.Messages.Add(new Message
            {
                Name = "Burak Kam",
                Email = "burak.kam@universite.edu.tr",
                Subject = "NTP Dönem Sonu Projesi Hakkında",
                Content = "Merhaba Selim, katmanlı mimari ve Repository desenini uyguladığın portfolyo siteni inceledim. Başarılar dilerim.",
                IsRead = false,
                CreatedDate = DateTime.Now.AddDays(-1)
            });
            _context.SaveChanges();
        }
    }
}
