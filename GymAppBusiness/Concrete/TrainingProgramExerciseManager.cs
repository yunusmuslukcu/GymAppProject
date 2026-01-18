using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using GymAppBusiness.Abstract;
using GymAppDataAccess.Abstract;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class TrainingProgramExerciseManager : ITrainingProgramExerciseService
    {
        private readonly ITrainingProgramExerciseRepository _tpeRepository;

        public TrainingProgramExerciseManager(ITrainingProgramExerciseRepository tpeRepository)
        {
            _tpeRepository = tpeRepository;
        }

        public void TAdd(TrainingProgramExercise entity) => _tpeRepository.Add(entity);
        public void TDelete(TrainingProgramExercise entity) => _tpeRepository.Delete(entity);
        public void TUpdate(TrainingProgramExercise entity) => _tpeRepository.Update(entity);
        public List<TrainingProgramExercise> TGetAll() => _tpeRepository.GetAll();
        public TrainingProgramExercise TGetById(int id) => _tpeRepository.GetById(id)!;
        public List<TrainingProgramExercise> TGetByFilter(Expression<Func<TrainingProgramExercise, bool>> filter) 
            => _tpeRepository.GetByFilter(filter);
    }
}