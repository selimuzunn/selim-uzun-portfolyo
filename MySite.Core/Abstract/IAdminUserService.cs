using MySite.DTO.Concrete;

namespace MySite.Core.Abstract
{
    public interface IAdminUserService
    {
        bool ValidateUser(AdminLoginDto dto, out string fullName);
        bool ChangePassword(string userName, ChangePasswordDto dto);
    }
}
