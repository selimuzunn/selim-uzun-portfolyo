using System;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI
{
    public partial class SkillsPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            rptSkills.DataSource = SkillService.GetAll();
            rptSkills.DataBind();
        }
    }
}
