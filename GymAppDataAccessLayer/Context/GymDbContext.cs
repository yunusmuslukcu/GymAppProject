using Microsoft.EntityFrameworkCore;
using GymAppEntities;

namespace GymAppDataAccess.Context
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        // DbSet Tanımları (Veritabanı Tabloları)
        public DbSet<Member> Members { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<TrainingProgram> TrainingPrograms { get; set; }
        public DbSet<MemberTraining> MemberTrainings { get; set; }
        public DbSet<TrainingProgramExercise> TrainingProgramExercises { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // MemberCode unique index
            modelBuilder.Entity<Member>()
                .HasIndex(m => m.MemberCode)
                .IsUnique();

            // User username unique index
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Member -> MemberTraining ilişkisi
            modelBuilder.Entity<MemberTraining>()
                .HasOne(mt => mt.Member)
                .WithMany(m => m.MemberTrainings)
                .HasForeignKey(mt => mt.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // TrainingProgram -> MemberTraining ilişkisi
            modelBuilder.Entity<MemberTraining>()
                .HasOne(mt => mt.TrainingProgram)
                .WithMany(tp => tp.MemberTrainings)
                .HasForeignKey(mt => mt.TrainingProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            // TrainingProgram -> TrainingProgramExercise ilişkisi
            modelBuilder.Entity<TrainingProgramExercise>()
                .HasOne(tpe => tpe.TrainingProgram)
                .WithMany(tp => tp.ProgramExercises)
                .HasForeignKey(tpe => tpe.TrainingProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            // Exercise -> TrainingProgramExercise ilişkisi
            modelBuilder.Entity<TrainingProgramExercise>()
                .HasOne(tpe => tpe.Exercise)
                .WithMany(e => e.ProgramExercises)
                .HasForeignKey(tpe => tpe.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);

            // MemberTraining -> Exercise optional ilişkisi
            modelBuilder.Entity<MemberTraining>()
                .HasOne(mt => mt.Exercise)
                .WithMany()
                .HasForeignKey(mt => mt.ExerciseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
