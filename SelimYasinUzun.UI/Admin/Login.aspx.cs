using System;
using System.Web.Security;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    // [ADMİN GİRİŞ SAYFASI]
    // AdminBasePage yerine BasePage'den türer çünkü giriş yapmamış kullanıcıların bu sayfaya erişebilmesi gerekir.
    public partial class LoginPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Zaten giriş yapmış bir admin tekrar Login sayfasına gelirse doğrudan panele yönlendirilir.
            if (!IsPostBack && User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Admin/Default.aspx", true);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var dto = new AdminLoginDto
            {
                UserName = txtUserName.Text,
                Password = txtPassword.Text
            };

            if (!ValidateDto(new AdminLoginDtoValidator(), dto, out string errorHtml))
            {
                litError.Text = errorHtml;
                pnlError.Visible = true;
                return;
            }

            if (!AdminUserService.ValidateUser(dto, out string fullName))
            {
                litError.Text = "Kullanıcı adı veya şifre hatalı.";
                pnlError.Visible = true;
                return;
            }

            // FormsAuthentication.SetAuthCookie: Tarayıcıya şifreli kimlik doğrulama çerezi (cookie) yazar.
            // Bu çerez sayesinde AdminBasePage ve Web.config kullanıcının giriş yaptığını doğrular.
            Session["AdminFullName"] = fullName;
            FormsAuthentication.SetAuthCookie(dto.UserName.Trim(), false);
            Response.Redirect("~/Admin/Default.aspx", true);
        }
    }
}
