using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic
{
    internal class DataList<T> where T:BaseEntity
    {
        T[] data = [];
        public void Create(T elem)
        {
            Array.Resize(ref data, data.Length + 1);
            data[data.Length - 1] = elem;
        }
        public T GetById(int id)
        {
           return data.FirstOrDefault(m => m.Id == id);
        }

        public void Delete(int id)
        {
            T[] arr = [];
            foreach (var item in data)
            {
                if (item.Id !=id)
                {
                    Array.Resize(ref arr, arr.Length + 1);
                    arr[arr.Length - 1] = item;
                }
            }

            data = arr;
        }

        public T[] GetAll()
        {
            return data;
        }
    }
}
