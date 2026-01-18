using GymAppDataAccess.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppDataAccess.Concrete
{
    public class ExerciseRepository : GenericRepository<Exercise>, IExerciseRepository
    {
        public ExerciseRepository(GymDbContext context) : base(context)
        {
        }
    }
}
