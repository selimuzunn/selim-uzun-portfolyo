using FluentValidation;
using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.DTO.Validators
{
    // [DOĞRULAMA: FluentValidation]
    // Form verilerini try-catch ile yakalamak yerine, veritabanına gitmeden önce burada kurallarla kontrol ederiz.
    // AbstractValidator<T> sınıfından kalıtım alır ve kurallar yapıcı metot (constructor) içinde RuleFor ile yazılır.
    public class ProjectCreateDtoValidator : AbstractValidator<ProjectCreateDto>
    {
        public ProjectCreateDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Proje başlığı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Proje başlığı en fazla 120 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Proje açıklaması boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Proje açıklaması en az 10 karakter olmalıdır.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Lütfen bir kategori seçiniz.");
        }
    }

    public class ProjectUpdateDtoValidator : AbstractValidator<ProjectUpdateDto>
    {
        public ProjectUpdateDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz proje kaydı.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Proje başlığı boş bırakılamaz.")
                .MaximumLength(120).WithMessage("Proje başlığı en fazla 120 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Proje açıklaması boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Proje açıklaması en az 10 karakter olmalıdır.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Lütfen bir kategori seçiniz.");
        }
    }
}
