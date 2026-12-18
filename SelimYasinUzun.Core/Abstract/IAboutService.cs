using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface IAboutService
    {
        AboutDto? Get();
        void Update(AboutUpdateDto dto);
    }
}
