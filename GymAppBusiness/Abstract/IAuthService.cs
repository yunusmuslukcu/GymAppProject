using GymAppEntities;

namespace GymAppBusiness.Abstract
{
    /// <summary>
    /// Kimlik doğrulama sonucu
    /// </summary>
    public record AuthResult(bool Success, string Message, User? User = null);

    /// <summary>
    /// Kimlik doğrulama servisi interface'i
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Kullanıcı girişi yapar
        /// </summary>
        AuthResult Login(string username, string password);

        /// <summary>
        /// Yeni kullanıcı oluşturur
        /// </summary>
        void CreateUser(string username, string password, string role);

        /// <summary>
        /// Oturumu sonlandırır
        /// </summary>
        void Logout();

        /// <summary>
        /// Kullanıcı adı kontrolü
        /// </summary>
        bool IsUsernameExists(string username);
    }
}
