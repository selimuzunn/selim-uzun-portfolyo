using System;
using System.Web.UI.WebControls;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    // [PROJE EKLEME / DÜZENLEME SAYFASI]
    // Tek sayfa iki işlevi birden yürütür:
    // - URL'de ?id=... yoksa: Yeni Proje Ekleme (Create)
    // - URL'de ?id=5 varsa: Mevcut Projeyi Düzenleme (Update)
    public partial class AdminProjectEditPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Kategori açılır listesini (DropDownList) veritabanından doldurur.
            BindCategories();

            // QueryString'de geçerli bir id varsa mevcut kaydı çekip form alanlarını doldurur.
            if (int.TryParse(Request.QueryString["id"], out int id) && id > 0)
            {
                var dto = ProjectService.GetById(id);
                if (dto == null)
                {
                    Response.Redirect("~/Admin/Projects.aspx", true);
                    return;
                }

                Title = "Proje Düzenle";
                hdnId.Value = dto.Id.ToString();
                txtTitle.Text = dto.Title;
                ddlCategory.SelectedValue = dto.CategoryId.ToString();
                txtDescription.Text = dto.Description;
                txtTechnologies.Text = dto.Technologies;
                txtImageUrl.Text = dto.ImageUrl;
                txtGithubUrl.Text = dto.GithubUrl;
                btnSave.Text = "Güncelle";
            }
            else
            {
                Title = "Yeni Proje";
            }
        }

        private void BindCategories()
        {
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("-- Kategori Seçiniz --", "0"));
            foreach (var cat in CategoryService.GetAll())
            {
                ddlCategory.Items.Add(new ListItem(cat.Name, cat.Id.ToString()));
            }
        }

        // Kaydet/Güncelle butonuna tıklandığında HiddenField (hdnId) değerine göre Create veya Update çalıştırır.
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int.TryParse(hdnId.Value, out int id);
            int.TryParse(ddlCategory.SelectedValue, out int categoryId);

            if (id > 0)
            {
                Title = "Proje Düzenle";
                var dto = new ProjectUpdateDto
                {
                    Id = id,
                    Title = txtTitle.Text,
                    CategoryId = categoryId,
                    Description = txtDescription.Text,
                    Technologies = txtTechnologies.Text,
                    ImageUrl = txtImageUrl.Text,
                    GithubUrl = txtGithubUrl.Text
                };

                if (!ValidateDto(new ProjectUpdateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                ProjectService.Update(dto);
                SetSuccess("Proje güncellendi.");
            }
            else
            {
                Title = "Yeni Proje";
                var dto = new ProjectCreateDto
                {
                    Title = txtTitle.Text,
                    CategoryId = categoryId,
                    Description = txtDescription.Text,
                    Technologies = txtTechnologies.Text,
                    ImageUrl = txtImageUrl.Text,
                    GithubUrl = txtGithubUrl.Text
                };

                if (!ValidateDto(new ProjectCreateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                ProjectService.Add(dto);
                SetSuccess("Proje eklendi.");
            }

            Response.Redirect("~/Admin/Projects.aspx", true);
        }
    }
}
