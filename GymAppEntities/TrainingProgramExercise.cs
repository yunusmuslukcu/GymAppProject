using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymAppEntities
{
    public class TrainingProgramExercise
    {
        public int Id { get; set; }

        public int TrainingProgramId { get; set; }
        public TrainingProgram TrainingProgram { get; set; }

        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; }

        public int Sets { get; set; } // Kaç set?
        public int Reps { get; set; } // Kaç tekrar?
    }
}
