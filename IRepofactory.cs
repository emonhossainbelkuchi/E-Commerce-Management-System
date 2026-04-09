using E_Commerce_project0._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1.Repository_Factory
{
    public interface IRepofactory
    {
        IRepository<T> createRepo<T>() where T : Base;
    }
}
