using System;
using System.Linq;
using System.Text;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI
{
    // [PROJELER SAYFASI] Kategoriye göre filtreleme (?categoryId=...) ve proje listeleme işlemlerini yürütür.
    public partial class ProjectsPage : BasePage
    {
        // ASPX tarafında aktif kategori butonunu koyu renk (btn-navy) göstermek için seçili kategori Id'si tutulur.
        protected int? SelectedCategoryId { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // QueryString okuma: URL'de ?categoryId=2 varsa güvenli şekilde int'e çevrilir (TryParse hata fırlatmaz).
            if (int.TryParse(Request.QueryString["categoryId"], out int catId) && catId > 0)
            {
                SelectedCategoryId = catId;
            }

            rptCategories.DataSource = CategoryService.GetAll();
            rptCategories.DataBind();

            // Kategori seçiliyse sadece o kategorinin projelerini, değilse tüm projeleri getirir.
            var projects = SelectedCategoryId.HasValue
                ? ProjectService.GetByCategory(SelectedCategoryId.Value)
                : ProjectService.GetAll();

            if (projects.Count == 0)
            {
                pnlEmpty.Visible = true;
                pnlList.Visible = false;
            }
            else
            {
                pnlEmpty.Visible = false;
                pnlList.Visible = true;
                rptProjects.DataSource = projects;
                rptProjects.DataBind();
            }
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

        protected string RenderTechTags(object? technologiesObj)
        {
            var techs = SplitTechnologies(technologiesObj?.ToString()).ToList();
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
