using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminAboutPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var about = AboutService.Get();
            if (about == null) return;

            hdnId.Value = about.Id.ToString();
            txtFullName.Text = about.FullName;
            txtTitle.Text = about.Title;
            txtDescription.Text = about.Description;
            txtEmail.Text = about.Email;
            txtPhone.Text = about.Phone;
            txtLocation.Text = about.Location;
            txtImageUrl.Text = about.ImageUrl;
            txtGithubUrl.Text = about.GithubUrl;
            txtLinkedInUrl.Text = about.LinkedInUrl;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int.TryParse(hdnId.Value, out int id);

            var dto = new AboutUpdateDto
            {
                Id = id,
                FullName = txtFullName.Text,
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Location = txtLocation.Text,
                ImageUrl = txtImageUrl.Text,
                GithubUrl = txtGithubUrl.Text,
                LinkedInUrl = txtLinkedInUrl.Text
            };

            if (!ValidateDto(new AboutUpdateDtoValidator(), dto, out string errorHtml))
            {
                litErrors.Text = errorHtml;
                pnlError.Visible = true;
                return;
            }

            AboutService.Update(dto);
            SetSuccess("Hakkımda bilgileri güncellendi.");
            Response.Redirect("~/Admin/About.aspx", true);
        }
    }
}
