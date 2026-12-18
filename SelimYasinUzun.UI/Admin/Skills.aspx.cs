using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminSkillsPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            rptSkills.DataSource = SkillService.GetAll();
            rptSkills.DataBind();
        }

        protected void rptSkills_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && int.TryParse(e.CommandArgument?.ToString(), out int id))
            {
                SkillService.Delete(id);
                SetSuccess("Yetenek silindi.");
                Response.Redirect("~/Admin/Skills.aspx", true);
            }
        }
    }
}
