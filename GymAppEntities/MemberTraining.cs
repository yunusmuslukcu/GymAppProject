using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymAppEntities
{
    public class MemberTraining
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int TrainingProgramId { get; set; }
        public TrainingProgram TrainingProgram { get; set; }

        public int? ExerciseId { get; set; } // Opsiyonel egzersiz ataması
        public Exercise? Exercise { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } // Bitiş tarihi boş olabilir (aktifse)
    }
}
