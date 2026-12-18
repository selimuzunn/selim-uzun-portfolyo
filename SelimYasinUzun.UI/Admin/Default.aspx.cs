using System;
using System.Linq;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class DashboardPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            litProjectCount.Text = ProjectService.GetAll().Count.ToString();
            litCategoryCount.Text = CategoryService.GetAll().Count.ToString();
            litSkillCount.Text = SkillService.GetAll().Count.ToString();
            litUnreadMessageCount.Text = MessageService.GetUnreadCount().ToString();

            rptRecentMessages.DataSource = MessageService.GetAll().Take(5).ToList();
            rptRecentMessages.DataBind();
        }
    }
}
