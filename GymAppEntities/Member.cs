using System;
using System.Collections.Generic;

namespace GymAppEntities
{
    public class Member
    {
        public int Id { get; set; }
        public string MemberCode { get; set; } = null!;  // BiruniGYM-0000 format
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Computed properties for display
        public string FullName => $"{FirstName} {LastName}";
        public string DisplayName => $"{MemberCode} - {FullName}";

        // Bir üyenin birden fazla program kaydı olabilir (Many-to-Many)
        public List<MemberTraining> MemberTrainings { get; set; } = new List<MemberTraining>();
    }
}
