using System;
using System.Linq;
using System.Text;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI
{
    // [ANA SAYFA (Default.aspx CodeBehind)]
    // BasePage'den kalıtım alarak servislere ve yardımcı metotlara doğrudan erişir.
    public partial class DefaultPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // IsPostBack: Sayfa ilk kez açıldığında false, bir butona basılıp sunucuya geri gönderildiğinde true olur.
            // İlk açılışta verileri bir kez yüklemek için "if (IsPostBack) return;" kullanılır.
            if (IsPostBack) return;

            // Hakkımda bilgisini Core katmanındaki AboutService üzerinden çekip Literal/Image kontrollerine yazar.
            var about = AboutService.Get();
            litHeroTitle.Text = HtmlEncode(about?.Title ?? "Yazılım Geliştirici");
            litHeroFullName.Text = HtmlEncode(about?.FullName ?? "Selim Yasin Uzun");
            litHeroDescription.Text = HtmlEncode(about?.Description ?? string.Empty);

            string avatar = !string.IsNullOrWhiteSpace(about?.ImageUrl) ? about!.ImageUrl : "/images/selim-avatar.jpg";
            imgHeroAvatar.ImageUrl = ResolveUrl("~" + (avatar.StartsWith("/") ? avatar : "/" + avatar));
            imgHeroAvatar.AlternateText = about?.FullName ?? "Selim Yasin Uzun";

            // Repeater veri bağlama (Data Binding):
            // DataSource ile liste verilir, DataBind() çağrılınca ASPX'teki <ItemTemplate> her kayıt için tekrarlanır.
            rptProjects.DataSource = ProjectService.GetAll().Take(3).ToList();
            rptProjects.DataBind();

            rptSkills.DataSource = SkillService.GetAll().Take(5).ToList();
            rptSkills.DataBind();

            rptExperiences.DataSource = ExperienceService.GetAll().Take(3).ToList();
            rptExperiences.DataBind();
        }

        protected string GetProjectThumb(object? imageUrlObj)
        {
            string? url = imageUrlObj?.ToString();
            if (string.IsNullOrWhiteSpace(url))
                return ResolveUrl("~/images/project-portfolio.svg");

            if (url!.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return url;

            return ResolveUrl("~" + (url.StartsWith("/") ? url : "/" + url));
        }

        protected string RenderTechTags(object? technologiesObj, int maxCount)
        {
            var techs = SplitTechnologies(technologiesObj?.ToString(), maxCount).ToList();
            if (techs.Count == 0) return string.Empty;

            var sb = new StringBuilder("<div class=\"mb-3\">");
            foreach (var tech in techs)
            {
                sb.Append("<span class=\"tech-tag\">").Append(HtmlEncode(tech)).Append("</span>");
            }
            sb.Append("</div>");
            return sb.ToString();
        }

        protected string RenderGithubButton(object? githubUrlObj, string label)
        {
            string? githubUrl = githubUrlObj?.ToString();
            if (string.IsNullOrWhiteSpace(githubUrl)) return string.Empty;
            return $"<div class=\"pt-2 border-top\"><a href=\"{HtmlEncode(githubUrl)}\" target=\"_blank\" class=\"btn btn-sm btn-navy\">{HtmlEncode(label)}</a></div>";
        }
    }
}
