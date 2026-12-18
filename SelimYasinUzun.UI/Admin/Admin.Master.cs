using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace SelimYasinUzun.UI.Admin
{
    // Admin panelinin ortak üst menü şablonu. Flash (başarı/hata) bildirimlerini ve Çıkış işlemini yönetir.
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Session'da bekleyen tek kullanımlık başarı mesajı varsa ekranda göster ve Session'dan sil.
            if (Session["FlashSuccess"] is string successMsg && !string.IsNullOrEmpty(successMsg))
            {
                litFlashSuccess.Text = HttpUtility.HtmlEncode(successMsg);
                pnlFlashSuccess.Visible = true;
                Session.Remove("FlashSuccess");
            }

            if (Session["FlashError"] is string errorMsg && !string.IsNullOrEmpty(errorMsg))
            {
                litFlashError.Text = HttpUtility.HtmlEncode(errorMsg);
                pnlFlashError.Visible = true;
                Session.Remove("FlashError");
            }
        }

        // Çıkış Yap butonu: FormsAuthentication çerezini ve Session oturumunu temizleyip Login sayfasına yönlendirir.
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Response.Redirect("~/Admin/Login.aspx", true);
        }
    }
}
