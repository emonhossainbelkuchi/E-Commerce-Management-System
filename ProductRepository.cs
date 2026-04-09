using E_Commerce_project0._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1.Repository_Factory
{
    public class ProductRepository<T> : IRepository<T> where T : Base
    {
        private readonly List<T> items = new List<T>();
        public void Add(T Item)
        {
            this.items.Add(Item);
        }
        public void AddRange(IEnumerable<T> range)
        {
            foreach (var item in range)
            {
                this.items.Add(item);
            }
        }
        public void Delete(int Id)
        {
            var itemToRemove = this.items.FirstOrDefault(i => i.ID == Id);
            if (itemToRemove != null)
            {
                this.items.Remove(itemToRemove);
            }
        }
        public List<T> GetAll()
        {
            return this.items.ToList();
        }

        public T GetById(int id)
        {
            return this.items.FirstOrDefault(i => i.ID == id);
        }

        public void Update(T Item)
        {
            int index = this.items.FindIndex(s => s.ID == Item.ID);
            if (index != -1)
            {
                this.items[index] = Item;
            }
            else
            {
                Console.WriteLine("Item not found to update!");
            }
        }
    }
}
