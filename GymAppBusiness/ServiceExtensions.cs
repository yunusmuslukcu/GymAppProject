using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GymAppBusiness.Abstract;
using GymAppBusiness.Concrete;
using GymAppBusiness.Security;
using GymAppDataAccess.Abstract;
using GymAppDataAccess.Concrete;
using GymAppDataAccess.Context;

namespace GymAppBusiness
{
    /// <summary>
    /// DI Container'a tüm servisleri kaydetmek için extension method
    /// </summary>
    public static class ServiceExtensions
    {
        public static IServiceCollection AddGymAppServices(
            this IServiceCollection services, 
            string connectionString)
        {
            // DbContext - SQL Server
            services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Repositories
            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IExerciseRepository, ExerciseRepository>();
            services.AddScoped<ITrainingProgramRepository, TrainingProgramRepository>();
            services.AddScoped<IMemberTrainingRepository, MemberTrainingRepository>();
            services.AddScoped<ITrainingProgramExerciseRepository, TrainingProgramExerciseRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Services/Managers
            services.AddScoped<IMemberService, MemberManager>();
            services.AddScoped<IExerciseService, ExerciseManager>();
            services.AddScoped<ITrainingProgramService, TrainingProgramManager>();
            services.AddScoped<IMemberTrainingService, MemberTrainingManager>();
            services.AddScoped<ITrainingProgramExerciseService, TrainingProgramExerciseManager>();
            
            // Auth & Security
            services.AddScoped<IAuthService, AuthManager>();
            services.AddSingleton<CurrentUserSession>();
            
            // Seed
            services.AddScoped<ISeedService, SeedManager>();

            return services;
        }
    }
}
