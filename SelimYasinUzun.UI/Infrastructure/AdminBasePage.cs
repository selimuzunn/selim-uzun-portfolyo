using System;

namespace SelimYasinUzun.UI.Infrastructure
{
    // [YÖNETİM PANELİ GÜVENLİK TEMEL SINIFI]
    // BasePage'den kalıtım (Inheritance) alır; tüm Admin/*.aspx sayfaları (Login hariç) bu sınıftan türer.
    // Hem Web.config <location path="Admin"> kuralı hem de buradaki OnInit kontrolü ile çift katmanlı yetki koruması sağlar.
    public abstract class AdminBasePage : BasePage
    {
        // OnInit: Sayfa yaşam döngüsünde Page_Load'dan önce çalışır.
        // Kullanıcı giriş yapmamışsa (IsAuthenticated == false) sayfa yüklenmeden Login.aspx'e yönlendirilir.
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Admin/Login.aspx", true);
            }
        }

        // Flash Mesajlar: Redirect sonrası bir kez gösterilip silinecek başarı/hata bildirimlerini Session'da saklar.
        // Bu mesajlar Admin.Master.cs içinde okunup ekrana basılır ve hemen Session'dan temizlenir.
        protected void SetSuccess(string message)
        {
            Session["FlashSuccess"] = message;
        }

        protected void SetError(string message)
        {
            Session["FlashError"] = message;
        }

        // FormsAuthentication çerezinden giriş yapan yöneticinin kullanıcı adını okur.
        protected string CurrentAdminUserName =>
            string.IsNullOrWhiteSpace(User?.Identity?.Name) ? "admin" : User!.Identity!.Name;
    }
}
