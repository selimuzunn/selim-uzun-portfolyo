using MySite.DTO.Concrete;

namespace MySite.Core.Abstract
{
    public interface IAboutService
    {
        AboutDto? Get();
        void Update(AboutUpdateDto dto);
    }
}
