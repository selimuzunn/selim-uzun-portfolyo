using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminCategoriesPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            BindData();
        }

        private void BindData()
        {
            rptCategories.DataSource = CategoryService.GetAll();
            rptCategories.DataBind();
        }

        // Silme komutu: CategoryService.Delete(id) bağlı proje varsa false döner ve kullanıcıya uyarı mesajı gösterilir.
        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && int.TryParse(e.CommandArgument?.ToString(), out int id))
            {
                bool deleted = CategoryService.Delete(id);
                if (!deleted)
                    SetError("Bu kategoriye bağlı projeler olduğu için silinemedi. Önce projeleri güncelleyin.");
                else
                    SetSuccess("Kategori silindi.");

                Response.Redirect("~/Admin/Categories.aspx", true);
            }
        }
    }
}
