using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymAppEntities
{
    public class TrainingProgram
    {
        public int Id { get; set; }
        public string Name { get; set; } // Örn: Full Body
        public int DurationDays { get; set; } // Program kaç günlük?
        
        public int? ExerciseId { get; set; } // Opsiyonel egzersiz ataması
        public Exercise? Exercise { get; set; }

        // Bir programın içinde birçok hareket olur.
        public List<TrainingProgramExercise> ProgramExercises { get; set; } = new List<TrainingProgramExercise>();

        // Bu programı birçok üye alıyor olabilir.
        public List<MemberTraining> MemberTrainings { get; set; } = new List<MemberTraining>();
    }
}
