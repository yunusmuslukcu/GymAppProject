using GymAppDataAccess.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppDataAccess.Concrete
{
    public class TrainingProgramExerciseRepository : GenericRepository<TrainingProgramExercise>, ITrainingProgramExerciseRepository
    {
        public TrainingProgramExerciseRepository(GymDbContext context) : base(context)
        {
        }
    }
}
