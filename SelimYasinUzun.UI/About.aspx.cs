using System;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI
{
    public partial class AboutPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var about = AboutService.Get();
            litTitle.Text = HtmlEncode(about?.Title ?? string.Empty);
            litFullName.Text = HtmlEncode(about?.FullName ?? "Selim Yasin Uzun");
            litDescription.Text = HtmlEncode(about?.Description ?? string.Empty);
            litEmail.Text = HtmlEncode(about?.Email ?? string.Empty);
            litPhone.Text = HtmlEncode(about?.Phone ?? string.Empty);
            litLocation.Text = HtmlEncode(about?.Location ?? string.Empty);

            string avatar = !string.IsNullOrWhiteSpace(about?.ImageUrl) ? about!.ImageUrl : "/images/selim-avatar.jpg";
            imgAvatar.ImageUrl = ResolveUrl("~" + (avatar.StartsWith("/") ? avatar : "/" + avatar));
            imgAvatar.AlternateText = about?.FullName ?? "Selim Yasin Uzun";

            if (!string.IsNullOrWhiteSpace(about?.GithubUrl))
            {
                lnkGithub.NavigateUrl = about!.GithubUrl;
                lnkGithub.Visible = true;
            }

            if (!string.IsNullOrWhiteSpace(about?.LinkedInUrl))
            {
                lnkLinkedIn.NavigateUrl = about!.LinkedInUrl;
                lnkLinkedIn.Visible = true;
            }

            rptExperiences.DataSource = ExperienceService.GetAll();
            rptExperiences.DataBind();
        }
    }
}
