using FluentValidation;
using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.DTO.Validators
{
    public class AboutUpdateDtoValidator : AbstractValidator<AboutUpdateDto>
    {
        public AboutUpdateDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad Soyad alanı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Ünvan alanı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Ünvan en fazla 120 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Hakkımda açıklaması boş bırakılamaz.")
                .MinimumLength(20).WithMessage("Açıklama en az 20 karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        }
    }
}
