using System;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminMessageDetailPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (!int.TryParse(Request.QueryString["id"], out int id) || id <= 0)
            {
                Response.Redirect("~/Admin/Messages.aspx", true);
                return;
            }

            var message = MessageService.GetById(id);
            if (message == null)
            {
                Response.Redirect("~/Admin/Messages.aspx", true);
                return;
            }

            MessageService.MarkAsRead(id);

            litSubject.Text = HtmlEncode(message.Subject);
            litDate.Text = message.CreatedDate.ToString("dd.MM.yyyy HH:mm");
            litName.Text = HtmlEncode(message.Name);
            lnkEmail.Text = HtmlEncode(message.Email);
            lnkEmail.NavigateUrl = "mailto:" + message.Email;
            litContent.Text = HtmlEncode(message.Content);
        }
    }
}
