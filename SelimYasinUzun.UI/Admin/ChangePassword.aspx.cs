using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminChangePasswordPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            var dto = new ChangePasswordDto
            {
                CurrentPassword = txtCurrentPassword.Text,
                NewPassword = txtNewPassword.Text,
                ConfirmPassword = txtConfirmPassword.Text
            };

            if (!ValidateDto(new ChangePasswordDtoValidator(), dto, out string errorHtml))
            {
                litErrors.Text = errorHtml;
                pnlError.Visible = true;
                return;
            }

            if (!AdminUserService.ChangePassword(CurrentAdminUserName, dto))
            {
                litErrors.Text = "Mevcut şifreniz yanlış.";
                pnlError.Visible = true;
                return;
            }

            SetSuccess("Şifreniz başarıyla güncellendi.");
            Response.Redirect("~/Admin/ChangePassword.aspx", true);
        }
    }
}
