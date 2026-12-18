using SelimYasinUzun.Core.Concrete;
using SelimYasinUzun.DataProvider.Abstract;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.DataProvider.Concrete
{
    // [VERİTABANI BAŞLATICI (Database Initializer / Seed)]
    // Uygulama ilk açıldığında (Global.asax -> Application_Start) bir kez çalışır.
    // Veritabanı yoksa otomatik oluşturur ve tablolar boşsa örnek (başlangıç) verilerini ekler.
    public class DbInitializer : IDbInitializer
    {
        private readonly SelimYasinUzunDbContext _context;

        public DbInitializer(SelimYasinUzunDbContext context)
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
            var existing = _context.Abouts.FirstOrDefault();
            if (existing != null)
            {
                bool changed = false;
                if (string.IsNullOrWhiteSpace(existing.ImageUrl) ||
                    existing.ImageUrl.EndsWith("selim-avatar.svg", System.StringComparison.OrdinalIgnoreCase))
                {
                    existing.ImageUrl = "/images/selim-avatar.jpg";
                    changed = true;
                }
                if (string.IsNullOrWhiteSpace(existing.GithubUrl) ||
                    existing.GithubUrl.Contains("github.com/selimyasinuzun"))
                {
                    existing.GithubUrl = "https://github.com/selimuzunn";
                    changed = true;
                }
                if (changed) _context.SaveChanges();
                return;
            }

            _context.Abouts.Add(new About
            {
                FullName = "Selim Yasin Uzun",
                Title = "Full-Stack .NET & Web Geliştirici",
                Description = "Merhaba, ben Selim Yasin Uzun. Nesne Tabanlı Programlama, Clean Architecture ve ASP.NET Web Forms (ASPX) mimarileri üzerine odaklanan bir yazılım geliştiricisiyim. MSSQL veritabanı tasarımı, katmanlı mimari, modern web arayüzleri ve sürdürülebilir backend sistemleri geliştiriyorum. Temiz kod yazmayı, tasarım desenlerini (Repository) gerçek projelerde uygulamayı ve kullanıcı dostu ürünler üretmeyi hedefliyorum.",
                ImageUrl = "/images/selim-avatar.jpg",
                Email = "selimyasinu@gmail.com",
                Phone = "05355935786",
                Location = "İzmir, Türkiye",
                GithubUrl = "https://github.com/selimuzunn",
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

                _context.Categories.AddRange(new[] { webCat, desktopCat });
                _context.SaveChanges();

                _context.Projects.AddRange(new[]
                {
                    new Project
                    {
                        Title = "Kişisel Portfolyo ve Yönetim Paneli (CMS)",
                        Description = "Clean Architecture ve 5 katmanlı mimari (Entity, DTO, Core, DataProvider, UI) kullanılarak geliştirilen, MSSQL veritabanlı dinamik portfolyo ve admin paneli projesi. Generic Repository deseni ve FluentValidation doğrulaması içerir.",
                        ImageUrl = "/images/project-portfolio.svg",
                        GithubUrl = "https://github.com/selimuzunn/selim-uzun-portfolyo",
                        Technologies = "ASP.NET Web Forms (ASPX), C#, MSSQL, Entity Framework 6, FluentValidation",
                        CategoryId = webCat.Id
                    },
                    new Project
                    {
                        Title = "MathLab – İnteraktif Matematik Laboratuvarı",
                        Description = "Matematikteki konuları eğlenceli oyunlara dönüştürmek ve soyut kavramları somutlaştırıp akılda kalıcı hale getirmek amacıyla geliştirilmiş interaktif web öğrenme platformu.",
                        ImageUrl = "/images/project-mobile.svg",
                        GithubUrl = "https://github.com/selimuzunn/mathlab-matematik-labaratuvar-",
                        Technologies = "HTML5, CSS3, JavaScript, İnteraktif Oyun Mekanikleri",
                        CategoryId = webCat.Id
                    }
                });
                _context.SaveChanges();
            }

            // İstenen özel projelerin mevcut veritabanında da eksiksiz ve güncel GitHub linkleriyle yer almasını sağla
            var webCategoryId = _context.Categories.FirstOrDefault(c => c.Name == "Web Geliştirme")?.Id
                ?? _context.Categories.First().Id;
            var automationCategoryId = _context.Categories.FirstOrDefault(c => c.Name == "Masaüstü & Otomasyon")?.Id
                ?? webCategoryId;

            if (!_context.Projects.Any(p => p.Title.Contains("Alumistok")))
            {
                _context.Projects.Add(new Project
                {
                    Title = "Alumistok – Alüminyum Atık Dönüştürme Projesi",
                    Description = "Endüstriyel ve evsel alüminyum atıkların toplanması, ayrıştırılması, geri dönüşüm süreçlerinin izlenmesi ve hammadde/raf kataloğu stok takibinin yapılmasını sağlayan sürdürülebilir dönüşüm yönetim sistemi.",
                    ImageUrl = "/images/project-alumistok.svg",
                    GithubUrl = "https://github.com/MCBU-MTBMYO-GP2-26-27/gp2-26-GRS1014",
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
                    GithubUrl = "https://github.com/emir-celik/suyum-guvende",
                    Technologies = "JavaScript, HTML5, CSS3, Bootstrap 5, Sensör Takip Modülü",
                    CategoryId = webCategoryId
                });
            }

            if (!_context.Projects.Any(p => p.Title.Contains("MathLab")))
            {
                _context.Projects.Add(new Project
                {
                    Title = "MathLab – İnteraktif Matematik Laboratuvarı",
                    Description = "Matematikteki konuları eğlenceli oyunlara dönüştürmek ve soyut kavramları somutlaştırıp akılda kalıcı hale getirmek amacıyla geliştirilmiş interaktif web öğrenme platformu.",
                    ImageUrl = "/images/project-mobile.svg",
                    GithubUrl = "https://github.com/selimuzunn/mathlab-matematik-labaratuvar-",
                    Technologies = "HTML5, CSS3, JavaScript, İnteraktif Oyun Mekanikleri",
                    CategoryId = webCategoryId
                });
            }

            // Mevcut kayıtlardaki eski/örnek GitHub linklerini gerçek repolarla senkronize et
            foreach (var p in _context.Projects.ToList())
            {
                if (p.Title.Contains("Portfolyo")) p.GithubUrl = "https://github.com/selimuzunn/selim-uzun-portfolyo";
                else if (p.Title.Contains("Alumistok")) p.GithubUrl = "https://github.com/MCBU-MTBMYO-GP2-26-27/gp2-26-GRS1014";
                else if (p.Title.Contains("Suyum Güvende")) p.GithubUrl = "https://github.com/emir-celik/suyum-guvende";
                else if (p.Title.Contains("MathLab")) p.GithubUrl = "https://github.com/selimuzunn/mathlab-matematik-labaratuvar-";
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
