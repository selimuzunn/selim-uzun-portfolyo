using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminMessagesPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            rptMessages.DataSource = MessageService.GetAll();
            rptMessages.DataBind();
        }

        protected void rptMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && int.TryParse(e.CommandArgument?.ToString(), out int id))
            {
                MessageService.Delete(id);
                SetSuccess("Mesaj silindi.");
                Response.Redirect("~/Admin/Messages.aspx", true);
            }
        }
    }
}
