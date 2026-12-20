using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_C__Advanced
{

    // Q2)) generic class Container<T> with Add and Get methods.
    internal class Container <T>
    {

        private T item;

        public void Add(T value)
        {
            item = value;
        }

        public T get()
        {
            return item;
        }


    }
}
