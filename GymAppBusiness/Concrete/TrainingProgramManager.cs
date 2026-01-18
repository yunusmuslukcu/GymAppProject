using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using GymAppBusiness.Abstract;
using GymAppBusiness.Exceptions;
using GymAppDataAccess.Abstract;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class TrainingProgramManager : ITrainingProgramService
    {
        private readonly ITrainingProgramRepository _trainingProgramRepository;

        public TrainingProgramManager(ITrainingProgramRepository trainingProgramRepository)
        {
            _trainingProgramRepository = trainingProgramRepository;
        }

        public void TAdd(TrainingProgram entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ValidationException("Program adı boş olamaz.");
            
            if (entity.DurationDays <= 0)
                throw new ValidationException("Program süresi 0'dan büyük olmalı.");

            _trainingProgramRepository.Add(entity);
        }

        public void TDelete(TrainingProgram entity) => _trainingProgramRepository.Delete(entity);
        public void TUpdate(TrainingProgram entity) => _trainingProgramRepository.Update(entity);
        public List<TrainingProgram> TGetAll() => _trainingProgramRepository.GetAll();
        public TrainingProgram TGetById(int id)
        {
            var program = _trainingProgramRepository.GetById(id);
            if (program == null)
                throw new NotFoundException($"ID {id} ile program bulunamadı.");
            return program;
        }
        public List<TrainingProgram> TGetByFilter(Expression<Func<TrainingProgram, bool>> filter) 
            => _trainingProgramRepository.GetByFilter(filter);
    }
}