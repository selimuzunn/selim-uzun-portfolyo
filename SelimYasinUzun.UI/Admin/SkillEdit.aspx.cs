using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminSkillEditPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (int.TryParse(Request.QueryString["id"], out int id) && id > 0)
            {
                var dto = SkillService.GetById(id);
                if (dto == null)
                {
                    Response.Redirect("~/Admin/Skills.aspx", true);
                    return;
                }

                Title = "Yetenek Düzenle";
                hdnId.Value = dto.Id.ToString();
                txtName.Text = dto.Name;
                txtCategory.Text = dto.Category;
                txtLevel.Text = dto.Level.ToString();
                btnSave.Text = "Güncelle";
            }
            else
            {
                Title = "Yeni Yetenek";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int.TryParse(hdnId.Value, out int id);
            int level = int.TryParse(txtLevel.Text, out int parsedLevel) ? parsedLevel : -1;

            if (id > 0)
            {
                Title = "Yetenek Düzenle";
                var dto = new SkillUpdateDto
                {
                    Id = id,
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    Level = level
                };

                if (!ValidateDto(new SkillUpdateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                SkillService.Update(dto);
                SetSuccess("Yetenek güncellendi.");
            }
            else
            {
                Title = "Yeni Yetenek";
                var dto = new SkillCreateDto
                {
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    Level = level
                };

                if (!ValidateDto(new SkillCreateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                SkillService.Add(dto);
                SetSuccess("Yetenek eklendi.");
            }

            Response.Redirect("~/Admin/Skills.aspx", true);
        }
    }
}
