using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI
{
    // [İLETİŞİM SAYFASI] Ziyaretçinin mesaj göndermesini sağlar; FluentValidation ile doğrulama yapar.
    public partial class ContactPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            LoadAboutInfo();

            // PRG (Post-Redirect-Get) deseni: Gönderim sonrası ?sent=1 ile yönlendirildiyse başarı mesajı gösterilir.
            // Böylece kullanıcı sayfayı F5 ile yenilese bile aynı mesaj tekrar gönderilmez.
            if (Request.QueryString["sent"] == "1")
            {
                pnlSuccess.Visible = true;
            }
        }

        private void LoadAboutInfo()
        {
            var about = AboutService.Get();
            litFullName.Text = HtmlEncode(about?.FullName ?? "Selim Yasin Uzun");
            litEmail.Text = HtmlEncode(about?.Email ?? string.Empty);
            litPhone.Text = HtmlEncode(about?.Phone ?? string.Empty);
            litLocation.Text = HtmlEncode(about?.Location ?? string.Empty);
        }

        // "Mesajı Gönder" butonuna tıklandığında (PostBack) çalışan olay metodu (Event Handler).
        protected void btnSend_Click(object sender, EventArgs e)
        {
            LoadAboutInfo();

            // Formdaki TextBox değerlerinden DTO oluşturulur (Entity doğrudan UI'da kullanılmaz).
            var dto = new MessageCreateDto
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                Subject = txtSubject.Text,
                Content = txtContent.Text
            };

            // FluentValidation doğrulaması: Kurallar sağlanmazsa veritabanına gitmeden Türkçe hata mesajları gösterilir.
            if (!ValidateDto(new MessageCreateDtoValidator(), dto, out string errorHtml))
            {
                litErrors.Text = errorHtml;
                pnlError.Visible = true;
                pnlSuccess.Visible = false;
                return;
            }

            MessageService.Add(dto);
            Response.Redirect("~/Contact.aspx?sent=1", true);
        }
    }
}
