using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_C__Advanced
{
    //Q14))
    public class SafeList <T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default;

            return items[index];
        }
    }
}
