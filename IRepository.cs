using E_Commerce_project0._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1.Repository_Factory
{
    public interface IRepository<T> where T : Base
    {
        List<T> GetAll();
        T GetById(int id);
        void AddRange(IEnumerable<T> range);
        void Add(T Item);
        void Update(T Item);
        void Delete(int Id);
    }
}
