using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminProjectsPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            rptProjects.DataSource = ProjectService.GetAll();
            rptProjects.DataBind();
        }

        // Repeater içindeki "Sil" LinkButton'una tıklandığında tetiklenir (OnItemCommand olayı).
        // CommandName="Delete" ve CommandArgument='<%# Eval("Id") %>' üzerinden hangi kaydın silineceği alınır.
        protected void rptProjects_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && int.TryParse(e.CommandArgument?.ToString(), out int id))
            {
                ProjectService.Delete(id);
                SetSuccess("Proje silindi.");
                Response.Redirect("~/Admin/Projects.aspx", true);
            }
        }
    }
}
