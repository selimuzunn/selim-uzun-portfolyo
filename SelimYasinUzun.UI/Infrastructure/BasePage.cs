using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using FluentValidation;
using FluentValidation.Results;
using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.Core.Concrete;
using SelimYasinUzun.DataProvider.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.UI.Infrastructure
{
    // [KALITIM (Inheritance) & ORTAK SAYFA ALTYAPISI]
    // Tüm ASPX sayfaları System.Web.UI.Page yerine bu abstract (soyut) BasePage sınıfından miras alır.
    // Böylece DbContext yönetimi, servis erişimi, FluentValidation doğrulama ve XSS koruması tek merkezde toplanır.
    // NOT: Servisler doğrudan "new EfRepository<T>(DbContext)" ile oluşturulur; Factory tasarım deseni kullanılmaz.
    public abstract class BasePage : Page
    {
        // Her HTTP sayfa isteği için tek bir SelimYasinUzunDbContext örneği kullanılır (istek bazlı yaşam ömrü).
        private SelimYasinUzunDbContext? _dbContext;

        // Lazy Initialization (İhtiyaç Anında Oluşturma): DbContext sadece ilk kullanıldığında new'lenir.
        protected SelimYasinUzunDbContext DbContext
        {
            get
            {
                if (_dbContext == null)
                {
                    _dbContext = new SelimYasinUzunDbContext();
                }
                return _dbContext;
            }
        }

        // Servis alanları (Caching): Aynı sayfa içinde servis birden fazla çağrılırsa tekrar new'lenmez.
        private IAboutService? _aboutService;
        private ICategoryService? _categoryService;
        private IProjectService? _projectService;
        private ISkillService? _skillService;
        private IExperienceService? _experienceService;
        private IMessageService? _messageService;
        private IAdminUserService? _adminUserService;

        // "??=" operatörü: Alan null ise sağdaki nesneyi oluşturup atar, değilse mevcut olanı döndürür.
        // Her servis, ilgili Entity için doğrudan EfRepository<T> ile beslenir (Constructor Injection).
        protected IAboutService AboutService =>
            _aboutService ??= new AboutService(new EfRepository<About>(DbContext));

        protected ICategoryService CategoryService =>
            _categoryService ??= new CategoryService(new EfRepository<Category>(DbContext), new EfRepository<Project>(DbContext));

        protected IProjectService ProjectService =>
            _projectService ??= new ProjectService(new EfRepository<Project>(DbContext));

        protected ISkillService SkillService =>
            _skillService ??= new SkillService(new EfRepository<Skill>(DbContext));

        protected IExperienceService ExperienceService =>
            _experienceService ??= new ExperienceService(new EfRepository<Experience>(DbContext));

        protected IMessageService MessageService =>
            _messageService ??= new MessageService(new EfRepository<Message>(DbContext));

        protected IAdminUserService AdminUserService =>
            _adminUserService ??= new AdminUserService(new EfRepository<AdminUser>(DbContext));

        // Ortak FluentValidation doğrulama metodu:
        // DTO nesnesini ilgili Validator ile kontrol eder; hata varsa HTML liste (<ul><li>...) olarak döndürür.
        protected bool ValidateDto<T>(IValidator<T> validator, T dto, out string errorHtml)
        {
            ValidationResult result = validator.Validate(dto);
            if (result.IsValid)
            {
                errorHtml = string.Empty;
                return true;
            }

            var sb = new StringBuilder();
            sb.Append("<ul class=\"mb-0 ps-3\">");
            foreach (var err in result.Errors)
            {
                sb.Append("<li>");
                // HtmlEncode: Hata mesajı içindeki özel karakterlerin HTML olarak yorumlanmasını engeller.
                sb.Append(HttpUtility.HtmlEncode(err.ErrorMessage));
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            errorHtml = sb.ToString();
            return false;
        }

        // XSS (Cross-Site Scripting) Güvenlik Koruması:
        // Kullanıcı/veritabanı metinlerindeki <script> gibi zararlı HTML etiketlerini güvenli metne çevirir.
        protected static string HtmlEncode(string? text)
        {
            return HttpUtility.HtmlEncode(text ?? string.Empty);
        }

        // Repeater içindeki Eval("...") dönüş tipi object olduğu için bu aşırı yükleme (Method Overloading) kullanılır.
        protected static string HtmlEncode(object? value)
        {
            return HttpUtility.HtmlEncode(value == null ? string.Empty : value.ToString());
        }

        // Virgülle ayrılmış teknoloji metnini ("C#, MSSQL, EF6") parçalayıp rozet (badge) listesine çevirir.
        protected static IEnumerable<string> SplitTechnologies(string? technologies, int maxCount = 0)
        {
            if (string.IsNullOrWhiteSpace(technologies))
                return Enumerable.Empty<string>();

            var items = technologies!
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t));

            return maxCount > 0 ? items.Take(maxCount) : items;
        }

        // ASP.NET Sayfa Yaşam Döngüsü - OnUnload:
        // Sayfa HTML üretip istemciye gönderildikten hemen sonra çalışır.
        // DbContext'i Dispose ederek veritabanı bağlantısını ve belleği serbest bırakır (bağlantı sızıntısını önler).
        protected override void OnUnload(EventArgs e)
        {
            base.OnUnload(e);
            if (_dbContext != null)
            {
                _dbContext.Dispose();
                _dbContext = null;
            }
        }
    }
}
