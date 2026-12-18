using System;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.DTO.Validators;
using SelimYasinUzun.UI.Infrastructure;

namespace SelimYasinUzun.UI.Admin
{
    public partial class AdminExperienceEditPage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (int.TryParse(Request.QueryString["id"], out int id) && id > 0)
            {
                var dto = ExperienceService.GetById(id);
                if (dto == null)
                {
                    Response.Redirect("~/Admin/Experiences.aspx", true);
                    return;
                }

                Title = "Deneyim / Eğitim Düzenle";
                hdnId.Value = dto.Id.ToString();
                txtCompany.Text = dto.Company;
                txtPosition.Text = dto.Position;
                txtStartDate.Text = dto.StartDate;
                txtEndDate.Text = dto.EndDate;
                txtDescription.Text = dto.Description;
                chkIsEducation.Checked = dto.IsEducation;
                btnSave.Text = "Güncelle";
            }
            else
            {
                Title = "Yeni Deneyim / Eğitim";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int.TryParse(hdnId.Value, out int id);

            if (id > 0)
            {
                Title = "Deneyim / Eğitim Düzenle";
                var dto = new ExperienceUpdateDto
                {
                    Id = id,
                    Company = txtCompany.Text,
                    Position = txtPosition.Text,
                    StartDate = txtStartDate.Text,
                    EndDate = txtEndDate.Text,
                    Description = txtDescription.Text,
                    IsEducation = chkIsEducation.Checked
                };

                if (!ValidateDto(new ExperienceUpdateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                ExperienceService.Update(dto);
                SetSuccess("Deneyim / Eğitim kaydı güncellendi.");
            }
            else
            {
                Title = "Yeni Deneyim / Eğitim";
                var dto = new ExperienceCreateDto
                {
                    Company = txtCompany.Text,
                    Position = txtPosition.Text,
                    StartDate = txtStartDate.Text,
                    EndDate = txtEndDate.Text,
                    Description = txtDescription.Text,
                    IsEducation = chkIsEducation.Checked
                };

                if (!ValidateDto(new ExperienceCreateDtoValidator(), dto, out string errorHtml))
                {
                    litErrors.Text = errorHtml;
                    pnlError.Visible = true;
                    return;
                }

                ExperienceService.Add(dto);
                SetSuccess("Deneyim / Eğitim kaydı eklendi.");
            }

            Response.Redirect("~/Admin/Experiences.aspx", true);
        }
    }
}
