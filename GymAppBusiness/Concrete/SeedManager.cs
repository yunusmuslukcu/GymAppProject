using System;
using System.Collections.Generic;
using System.Linq;
using GymAppBusiness.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class SeedManager : ISeedService
    {
        private readonly GymDbContext _context;
        private readonly IAuthService _authService;
        private readonly IMemberService _memberService;

        // Varsayilan egzersizler
        private static readonly List<(string Name, string MuscleGroup, string Difficulty, string Description)> DefaultExercises = new()
        {
            ("Barbell Curl", "On Kol", "Orta", "Biceps icin temel egzersiz"),
            ("Hammer Curl", "On Kol", "Kolay", "On kol ve biceps icin"),
            ("Preacher Curl", "On Kol", "Orta", "Izole biceps calismasi"),
            ("Triceps Pushdown", "Arka Kol", "Kolay", "Kablo ile triceps"),
            ("Skull Crusher", "Arka Kol", "Orta", "Barbell ile triceps"),
            ("Triceps Dips", "Arka Kol", "Zor", "Vucut agirligi ile triceps"),
            ("Bench Press", "Gogus", "Zor", "Gogus icin temel egzersiz"),
            ("Incline Dumbbell Press", "Gogus", "Orta", "Ust gogus odakli"),
            ("Cable Fly", "Gogus", "Kolay", "Gogus izolasyonu"),
            ("Push Up", "Gogus", "Kolay", "Vucut agirligi ile gogus"),
            ("Lat Pulldown", "Sirt", "Orta", "Lat kaslari icin"),
            ("Barbell Row", "Sirt", "Zor", "Sirt kalinligi icin"),
            ("Deadlift", "Sirt", "Zor", "Tum vucut compound hareketi"),
            ("Cable Row", "Sirt", "Orta", "Sirt kalinligi icin"),
            ("Shoulder Press", "Omuz", "Orta", "Omuz icin temel egzersiz"),
            ("Lateral Raise", "Omuz", "Kolay", "Yan deltoid icin"),
            ("Front Raise", "Omuz", "Kolay", "On deltoid icin"),
            ("Face Pull", "Omuz", "Kolay", "Arka deltoid ve rotator cuff"),
            ("Squat", "Bacak", "Zor", "Bacak icin temel egzersiz"),
            ("Leg Press", "Bacak", "Orta", "Makine ile bacak"),
            ("Leg Curl", "Bacak", "Kolay", "Hamstring izolasyonu"),
            ("Leg Extension", "Bacak", "Kolay", "Quadriceps izolasyonu"),
            ("Calf Raise", "Bacak", "Kolay", "Baldir egzersizi"),
            ("Plank", "Karin", "Orta", "Core stabilizasyonu"),
            ("Crunch", "Karin", "Kolay", "Temel karin egzersizi"),
            ("Leg Raise", "Karin", "Orta", "Alt karin odakli"),
            ("Russian Twist", "Karin", "Orta", "Oblik kaslar icin"),
        };

        // Demo uyeler
        private static readonly List<(string FirstName, string LastName, string Email, string Phone)> DefaultMembers = new()
        {
            ("Ahmet", "Yilmaz", "ahmet.yilmaz@email.com", "05321234567"),
            ("Mehmet", "Kaya", "mehmet.kaya@email.com", "05339876543"),
            ("Ayse", "Demir", "ayse.demir@email.com", "05421112233"),
            ("Fatma", "Celik", "fatma.celik@email.com", "05554443322"),
            ("Ali", "Ozturk", "ali.ozturk@email.com", "05067778899"),
            ("Zeynep", "Arslan", "zeynep.arslan@email.com", "05319998877"),
            ("Mustafa", "Sahin", "mustafa.sahin@email.com", "05426665544"),
            ("Elif", "Aydin", "elif.aydin@email.com", "05553332211"),
            ("Emre", "Yildiz", "emre.yildiz@email.com", "05068887766"),
            ("Selin", "Korkmaz", "selin.korkmaz@email.com", "05325554433"),
        };

        public SeedManager(GymDbContext context, IAuthService authService, IMemberService memberService)
        {
            _context = context;
            _authService = authService;
            _memberService = memberService;
        }

        public void SeedAll()
        {
            SeedExercises();
            SeedAdminUser();
            SeedMembers();
        }

        public void SeedExercises()
        {
            foreach (var (name, muscleGroup, difficulty, description) in DefaultExercises)
            {
                if (!_context.Exercises.Any(e => e.Name == name && e.MuscleGroup == muscleGroup))
                {
                    _context.Exercises.Add(new Exercise
                    {
                        Name = name,
                        MuscleGroup = muscleGroup,
                        Difficulty = difficulty,
                        Description = description
                    });
                }
            }
            _context.SaveChanges();
        }

        public void SeedAdminUser()
        {
            if (!_authService.IsUsernameExists("admin"))
            {
                _authService.CreateUser("admin", "Admin123!", "Admin");
            }
        }

        public void SeedMembers()
        {
            foreach (var (firstName, lastName, email, phone) in DefaultMembers)
            {
                // Email ile kontrol et (duplicate olmasin)
                if (!_context.Members.Any(m => m.Email == email))
                {
                    try
                    {
                        _memberService.TAdd(new Member
                        {
                            FirstName = firstName,
                            LastName = lastName,
                            Email = email,
                            Phone = phone
                        });
                    }
                    catch
                    {
                        // Sessizce devam et
                    }
                }
            }
        }
    }
}
