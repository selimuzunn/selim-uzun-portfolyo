using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface IAdminUserService
    {
        bool ValidateUser(AdminLoginDto dto, out string fullName);
        bool ChangePassword(string userName, ChangePasswordDto dto);
    }
}
