using System.Security.Cryptography;
using System.Text;
using SelimYasinUzun.Core.Abstract;
using SelimYasinUzun.DTO.Concrete;
using SelimYasinUzun.Entity.Concrete;

namespace SelimYasinUzun.Core.Concrete
{
    // Admin kullanıcı doğrulama (Login) ve şifre değiştirme iş kurallarını yöneten servis.
    public class AdminUserService : IAdminUserService
    {
        private readonly IRepository<AdminUser> _repository;

        // Constructor Injection: IRepository<AdminUser> dışarıdan verilir.
        public AdminUserService(IRepository<AdminUser> repository)
        {
            _repository = repository;
        }

        // Giriş doğrulaması: Kullanıcının girdiği şifreyi SHA-256 ile özetler ve veritabanındaki hash ile karşılaştırır.
        // "out string fullName": Doğrulama başarılıysa (true) yöneticinin adını da çağırana geri döndürür.
        public bool ValidateUser(AdminLoginDto dto, out string fullName)
        {
            fullName = string.Empty;
            string hash = ComputeSha256(dto.Password);
            string userName = dto.UserName.Trim();

            var user = _repository.GetAll()
                .FirstOrDefault(u => u.UserName == userName && u.PasswordHash == hash);

            if (user == null) return false;

            fullName = user.FullName;
            return true;
        }

        // Şifre değiştirme: Önce mevcut şifrenin doğruluğunu kontrol eder, doğruysa yeni şifreyi hash'leyip kaydeder.
        public bool ChangePassword(string userName, ChangePasswordDto dto)
        {
            string currentHash = ComputeSha256(dto.CurrentPassword);
            var user = _repository.GetAll()
                .FirstOrDefault(u => u.UserName == userName && u.PasswordHash == currentHash);

            if (user == null) return false;

            user.PasswordHash = ComputeSha256(dto.NewPassword);
            _repository.Update(user);
            return true;
        }

        // SHA-256 tek yönlü şifreleme (Hashing):
        // Şifreler geri döndürülemez özet (hash) haline getirilir; veritabanı ele geçirilse bile gerçek şifre okunamaz.
        // "using" bloğu SHA256 nesnesini işi bitince bellekten otomatik temizler (Dispose).
        public static string ComputeSha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? string.Empty));
                return BitConverter.ToString(bytes).Replace("-", string.Empty);
            }
        }
    }
}
