using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using GymAppBusiness.Abstract;
using GymAppBusiness.Exceptions;
using GymAppDataAccess.Abstract;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class ExerciseManager : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepository;

        public ExerciseManager(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public void TAdd(Exercise entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ValidationException("Egzersiz adı boş olamaz.");
            
            if (string.IsNullOrWhiteSpace(entity.MuscleGroup))
                throw new ValidationException("Kas grubu boş olamaz.");

            _exerciseRepository.Add(entity);
        }

        public void TDelete(Exercise entity) => _exerciseRepository.Delete(entity);
        public void TUpdate(Exercise entity) => _exerciseRepository.Update(entity);
        public List<Exercise> TGetAll() => _exerciseRepository.GetAll();
        public Exercise TGetById(int id) 
        {
            var exercise = _exerciseRepository.GetById(id);
            if (exercise == null)
                throw new NotFoundException($"ID {id} ile egzersiz bulunamadı.");
            return exercise;
        }
        public List<Exercise> TGetByFilter(Expression<Func<Exercise, bool>> filter) 
            => _exerciseRepository.GetByFilter(filter);
    }
}