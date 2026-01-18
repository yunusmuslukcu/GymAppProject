using GymAppDataAccess.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppDataAccess.Concrete
{
    public class TrainingProgramRepository : GenericRepository<TrainingProgram>, ITrainingProgramRepository
    {
        public TrainingProgramRepository(GymDbContext context) : base(context)
        {
        }
    }
}
