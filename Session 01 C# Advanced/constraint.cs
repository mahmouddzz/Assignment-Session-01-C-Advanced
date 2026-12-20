using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_C__Advanced
{
    //Q8))The class constraint ensures that the generic type T must be a reference type.
    public class constraint<T> where T : class
    {
        public T Value { get; set; }


    }

    //Q9))The new() constraint ensures that the generic type T has a public parameterless constructor.
    public class Q9 <T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
