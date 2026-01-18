using System;
using System.Linq;
using System.Text.RegularExpressions;
using GymAppBusiness.Abstract;
using GymAppBusiness.Security;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class AuthManager : IAuthService
    {
        private readonly GymDbContext _context;
        private readonly CurrentUserSession _session;
        
        private const int MaxAttempts = 5;
        private const int LockoutMinutes = 15;

        public AuthManager(GymDbContext context, CurrentUserSession session)
        {
            _context = context;
            _session = session;
        }

        public AuthResult Login(string username, string password)
        {
            // Input validation (whitelist - sadece alfanumerik ve ._ - karakterleri)
            if (!IsValidUsername(username))
                return new AuthResult(false, "Geçersiz kullanıcı adı formatı.");

            if (string.IsNullOrWhiteSpace(password))
                return new AuthResult(false, "Şifre boş olamaz.");

            // Kullanıcıyı bul
            var user = _context.Users.FirstOrDefault(u => 
                u.Username.ToLower() == username.ToLower().Trim() && u.IsActive);

            if (user == null)
            {
                // Güvenlik için aynı mesajı döndür (kullanıcı enumeration koruması)
                return new AuthResult(false, "Kullanıcı adı veya şifre hatalı.");
            }

            // Lockout kontrolü
            if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc > DateTime.UtcNow)
            {
                var remaining = (int)Math.Ceiling((user.LockoutEndUtc.Value - DateTime.UtcNow).TotalMinutes);
                return new AuthResult(false, $"Hesap kilitli. {remaining} dakika bekleyiniz.");
            }

            // Şifre doğrulama
            if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
            {
                user.FailedLoginCount++;
                
                if (user.FailedLoginCount >= MaxAttempts)
                {
                    user.LockoutEndUtc = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                    user.FailedLoginCount = 0;
                    _context.SaveChanges();
                    return new AuthResult(false, $"Çok fazla hatalı deneme. Hesap {LockoutMinutes} dakika kilitlendi.");
                }
                
                _context.SaveChanges();
                var remaining = MaxAttempts - user.FailedLoginCount;
                return new AuthResult(false, $"Kullanıcı adı veya şifre hatalı. Kalan deneme: {remaining}");
            }

            // Başarılı giriş - sayaçları sıfırla
            user.FailedLoginCount = 0;
            user.LockoutEndUtc = null;
            _context.SaveChanges();

            // Session'ı ayarla
            _session.Login(user);

            return new AuthResult(true, "Giriş başarılı.", user);
        }

        public void CreateUser(string username, string password, string role)
        {
            if (!IsValidUsername(username))
                throw new ArgumentException("Geçersiz kullanıcı adı formatı.");

            if (password.Length < 6)
                throw new ArgumentException("Şifre en az 6 karakter olmalı.");

            if (_context.Users.Any(u => u.Username.ToLower() == username.ToLower()))
                throw new InvalidOperationException("Bu kullanıcı adı zaten mevcut.");

            var (hash, salt) = PasswordHasher.Hash(password);
            
            _context.Users.Add(new User
            {
                Username = username.Trim(),
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = role,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            });
            
            _context.SaveChanges();
        }

        public void Logout()
        {
            _session.Logout();
        }

        public bool IsUsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username.ToLower() == username.ToLower().Trim());
        }

        /// <summary>
        /// Kullanıcı adı formatı kontrolü (SQL injection ve XSS koruması)
        /// Sadece alfanumerik, nokta, alt çizgi ve tire karakterlerine izin verir
        /// </summary>
        private static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;
            
            if (username.Length < 3 || username.Length > 50)
                return false;

            // Whitelist: sadece güvenli karakterler
            return Regex.IsMatch(username, @"^[a-zA-Z0-9._-]+$");
        }
    }
}
