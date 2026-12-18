using SelimYasinUzun.DTO.Abstract;

namespace SelimYasinUzun.DTO.Concrete
{
    public class AdminLoginDto : IDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ChangePasswordDto : IDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
