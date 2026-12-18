using FluentValidation;
using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.DTO.Validators
{
    public class ExperienceCreateDtoValidator : AbstractValidator<ExperienceCreateDto>
    {
        public ExperienceCreateDtoValidator()
        {
            RuleFor(x => x.Company)
                .NotEmpty().WithMessage("Kurum / Okul adı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Kurum / Okul adı en fazla 120 karakter olabilir.");

            RuleFor(x => x.Position)
                .NotEmpty().WithMessage("Pozisyon / Bölüm adı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Pozisyon / Bölüm adı en fazla 120 karakter olabilir.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Başlangıç tarihi boş bırakılamaz.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Bitiş tarihi boş bırakılamaz (Devam ediyorsa 'Devam Ediyor' yazabilirsiniz).");
        }
    }

    public class ExperienceUpdateDtoValidator : AbstractValidator<ExperienceUpdateDto>
    {
        public ExperienceUpdateDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz deneyim kaydı.");

            RuleFor(x => x.Company)
                .NotEmpty().WithMessage("Kurum / Okul adı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Kurum / Okul adı en fazla 120 karakter olabilir.");

            RuleFor(x => x.Position)
                .NotEmpty().WithMessage("Pozisyon / Bölüm adı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Pozisyon / Bölüm adı en fazla 120 karakter olabilir.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Başlangıç tarihi boş bırakılamaz.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Bitiş tarihi boş bırakılamaz.");
        }
    }
}
