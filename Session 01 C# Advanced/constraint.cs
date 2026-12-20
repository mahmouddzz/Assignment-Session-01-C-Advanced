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

        //Q10)) The interface constraint ensures that the generic type T must implement a specific interface.

        public class Container<T> where T : IComparable<T>
        {
            public T Value { get; set; }
        }

    }

    //Q11)) The base class constraint ensures that the generic type T must inherit from a specific base class.
    public class Q11<T> where T : Pair
    {
        public T Value { get; set; }
    }

    //Q12)) Can apply multiple constraints using commas after the where keyword.
    public class Q12<T> where T : class, IComparable<T>, new()
    {
        public T Value { get; set; }
    }

    //Q16))allows a generic type to use a more general (base) type instead of a more specific (derived) type.
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }
}
