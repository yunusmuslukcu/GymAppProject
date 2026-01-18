using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using GymAppBusiness.Abstract;
using GymAppDataAccess.Abstract;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class MemberTrainingManager : IMemberTrainingService
    {
        private readonly IMemberTrainingRepository _memberTrainingRepository;

        public MemberTrainingManager(IMemberTrainingRepository memberTrainingRepository)
        {
            _memberTrainingRepository = memberTrainingRepository;
        }

        public void TAdd(MemberTraining entity) => _memberTrainingRepository.Add(entity);
        public void TDelete(MemberTraining entity) => _memberTrainingRepository.Delete(entity);
        public void TUpdate(MemberTraining entity) => _memberTrainingRepository.Update(entity);
        public List<MemberTraining> TGetAll() => _memberTrainingRepository.GetAll();
        public MemberTraining TGetById(int id) => _memberTrainingRepository.GetById(id)!;
        public List<MemberTraining> TGetByFilter(Expression<Func<MemberTraining, bool>> filter) 
            => _memberTrainingRepository.GetByFilter(filter);
    }
}