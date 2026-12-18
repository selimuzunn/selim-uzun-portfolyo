using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminCategoryEditPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (int.TryParse(Request.QueryString["id"], out int id) && id > 0)
            {
                var dto = CategoryService.GetById(id);
                if (dto == null)
                {
                    Response.Redirect("~/Admin/Categories.aspx", true);
                    return;
                }

                Title = "Kategori Düzenle";
                hdnId.Value = dto.Id.ToString();
                txtName.Text = dto.Name;
                btnSave.Text = "Güncelle";
            }
            else
            {
                Title = "Yeni Kategori";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int.TryParse(hdnId.Value, out int id);

            if (id > 0)
            {
                Title = "Kategori Düzenle";
                var dto = new CategoryUpdateDto { Id = id, Name = txtName.Text };
                if (!ValidateDto(new CategoryUpdateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                CategoryService.Update(dto);
                SetSuccess("Kategori güncellendi.");
            }
            else
            {
                Title = "Yeni Kategori";
                var dto = new CategoryCreateDto { Name = txtName.Text };
                if (!ValidateDto(new CategoryCreateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                CategoryService.Add(dto);
                SetSuccess("Kategori eklendi.");
            }

            Response.Redirect("~/Admin/Categories.aspx", true);
        }
    }
}
