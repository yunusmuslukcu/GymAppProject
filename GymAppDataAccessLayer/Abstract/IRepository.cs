using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymAppDataAccess.Abstract
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll(); // Tüm verileri getir
        T GetById(int id); // Id'ye göre getir
        void Add(T entity); // Ekle
        void Update(T entity); // Güncelle
        void Delete(T entity); // Sil

        List<T> GetByFilter(Expression<Func<T, bool>> filter);
    }
}
