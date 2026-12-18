using System;
using System.Web;
using SelimYasinUzun.DataProvider.Concrete;

namespace SelimYasinUzun.UI
{
    // [ASP.NET WEB FORMS - UYGULAMA YAŞAM DÖNGÜSÜ (Global.asax)]
    // HttpApplication sınıfından miras alır. Web uygulaması genelindeki olayları (başlangıç, hata vb.) yakalar.
    public class Global : HttpApplication
    {
        // Application_Start: IIS / uygulama ilk kez ayağa kalktığında yalnızca 1 kez çalışır.
        // Veritabanı yoksa oluşturur ve başlangıç (seed) verilerini yükler.
        protected void Application_Start(object sender, EventArgs e)
        {
            // "using" bloğu, işlem bitince SelimYasinUzunDbContext'in Dispose() metodunu otomatik çağırır ve bağlantıyı kapatır.
            using (var context = new SelimYasinUzunDbContext())
            {
                var initializer = new DbInitializer(context);
                initializer.Initialize();
            }
        }
    }
}
