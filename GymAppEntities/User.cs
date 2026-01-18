using System;
using System.Collections.Generic;

namespace GymAppEntities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string PasswordSalt { get; set; } = null!;
        public string Role { get; set; } = "Staff";  // Admin, Staff
        public bool IsActive { get; set; } = true;
        public int FailedLoginCount { get; set; } = 0;
        public DateTime? LockoutEndUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
