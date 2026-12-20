using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_C__Advanced
{

    //Q20))
    public class Cache <TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime Expiration { get; set; }

            public CacheItem(TValue value, TimeSpan duration)
            {
                Value = value;
                Expiration = DateTime.UtcNow.Add(duration);
            }
        }

        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            items[key] = new CacheItem(value, duration);
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
                return items[key].Value;

            throw new KeyNotFoundException("Key not found or expired.");
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
                return false;

            if (DateTime.UtcNow >= items[key].Expiration)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
}
