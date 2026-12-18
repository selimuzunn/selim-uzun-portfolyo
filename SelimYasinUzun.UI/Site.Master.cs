using System;
using System.IO;
using System.Web.UI;

namespace SelimYasinUzun.UI
{
    // [MASTER PAGE (Şablon Sayfa)]
    // Tüm ziyaretçi sayfalarının ortak üst menü (navbar) ve alt bilgi (footer) şablonunu yönetir.
    // İçerik sayfaları sadece <asp:Content ContentPlaceHolderID="MainContent"> alanını doldurur.
    public partial class SiteMaster : MasterPage
    {
        // O an açık olan sayfa adına göre menü linkine Bootstrap "active" sınıfını ekler.
        protected string IsActive(string pageName)
        {
            string currentFile = Path.GetFileName(Request.Path) ?? string.Empty;
            if (string.IsNullOrEmpty(currentFile) && pageName.Equals("Default.aspx", StringComparison.OrdinalIgnoreCase))
            {
                return "active";
            }
            return currentFile.Equals(pageName, StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }
    }
}
