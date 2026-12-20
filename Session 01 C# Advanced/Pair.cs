using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_C__Advanced
{
    //Q3))Multiple type parameters allow a generic class or method to work with multiple different data types using more than one type parameter
    internal class Pair< TKey , TValue >
    {

        public TKey key { get; set; }
        public TValue value { get; set; }

        public Pair(TKey key , TValue value)
        {
            key = key;
            value = value;
        }

        //Q4)) A generic method is a method that can work with different data types using a type parameter.

        public static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }

        //Q5))

        public static T FindMax<T>(T first, T second) where T : IComparable<T>
        {
            return first.CompareTo(second) > 0 ? first : second;
        }


        //Q6)) A generic interface is an interface that can work with different data types using a type parameter.

        public interface IRepository<T>
        {
            void Add(T item);
            T GetById(int id);
            void Delete(T item);
        }

        //Q7)) The struct constraint ensures that the generic type T must be a value type.

        public class Container<T> where T : struct
        {
            public T Value { get; set; }
        }


    }
}
