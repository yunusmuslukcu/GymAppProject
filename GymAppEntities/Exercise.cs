using System;
using System.Collections.Generic;

namespace GymAppEntities
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MuscleGroup { get; set; } = null!;  // Ön Kol, Arka Kol, Göğüs, Sırt, Omuz, Bacak, Karın
        public string? Description { get; set; }
        public string? Difficulty { get; set; }  // Kolay, Orta, Zor

        // Computed property for display
        public string DisplayName => $"{Name} ({MuscleGroup})";

        // Bir hareket birçok programda yer alabilir
        public List<TrainingProgramExercise> ProgramExercises { get; set; } = new List<TrainingProgramExercise>();
    }
}
