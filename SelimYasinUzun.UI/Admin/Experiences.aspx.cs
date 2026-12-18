using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminExperiencesPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            rptExperiences.DataSource = ExperienceService.GetAll();
            rptExperiences.DataBind();
        }

        protected void rptExperiences_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && int.TryParse(e.CommandArgument?.ToString(), out int id))
            {
                ExperienceService.Delete(id);
                SetSuccess("Kayıt silindi.");
                Response.Redirect("~/Admin/Experiences.aspx", true);
            }
        }
    }
}
