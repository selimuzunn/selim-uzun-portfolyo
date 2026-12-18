using FluentValidation;
using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.DTO.Validators
{
    public class SkillCreateDtoValidator : AbstractValidator<SkillCreateDto>
    {
        public SkillCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Yetenek adı boş bırakılamaz.")
                .MaximumLength(60).WithMessage("Yetenek adı en fazla 60 karakter olabilir.");

            RuleFor(x => x.Level)
                .InclusiveBetween(0, 100).WithMessage("Yetenek seviyesi 0 ile 100 arasında olmalıdır.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Yetenek grubu boş bırakılamaz.");
        }
    }

    public class SkillUpdateDtoValidator : AbstractValidator<SkillUpdateDto>
    {
        public SkillUpdateDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz yetenek kaydı.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Yetenek adı boş bırakılamaz.")
                .MaximumLength(60).WithMessage("Yetenek adı en fazla 60 karakter olabilir.");

            RuleFor(x => x.Level)
                .InclusiveBetween(0, 100).WithMessage("Yetenek seviyesi 0 ile 100 arasında olmalıdır.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Yetenek grubu boş bırakılamaz.");
        }
    }
}
