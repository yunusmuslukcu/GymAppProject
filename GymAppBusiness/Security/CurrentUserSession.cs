using GymAppEntities;

namespace GymAppBusiness.Security
{
    /// <summary>
    /// Anlık oturum bilgilerini tutar (Singleton olarak DI'da register edilir)
    /// </summary>
    public class CurrentUserSession
    {
        public int? UserId { get; private set; }
        public string? Username { get; private set; }
        public string? Role { get; private set; }
        
        public bool IsLoggedIn => UserId.HasValue;
        public bool IsAdmin => Role == "Admin";
        public bool IsStaff => Role == "Staff";

        public void Login(User user)
        {
            UserId = user.Id;
            Username = user.Username;
            Role = user.Role;
        }

        public void Logout()
        {
            UserId = null;
            Username = null;
            Role = null;
        }
    }
}
