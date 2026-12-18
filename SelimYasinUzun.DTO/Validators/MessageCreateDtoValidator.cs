using FluentValidation;
using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.DTO.Validators
{
    // İletişim formundan gelen verilerin boş olmaması, geçerli e-posta formatında olması ve
    // minimum/maksimum karakter sınırlarına uyması için FluentValidation kuralları.
    public class MessageCreateDtoValidator : AbstractValidator<MessageCreateDto>
    {
        public MessageCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Adınız boş bırakılamaz.")
                .MinimumLength(2).WithMessage("Adınız en az 2 karakter olmalıdır.")
                .MaximumLength(80).WithMessage("Adınız en fazla 80 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Konu alanı boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Konu en az 3 karakter olmalıdır.")
                .MaximumLength(120).WithMessage("Konu en fazla 120 karakter olabilir.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Mesaj içeriği boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Mesajınız en az 10 karakter olmalıdır.");
        }
    }
}
