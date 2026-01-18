using GymAppDataAccess.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppDataAccess.Concrete
{
    public class MemberTrainingRepository : GenericRepository<MemberTraining>, IMemberTrainingRepository
    {
        public MemberTrainingRepository(GymDbContext context) : base(context)
        {
        }
    }
}
