using System.Runtime.Caching;
using VirtualAccountPortal.Shared.Exceptions;
using MemoryCache = System.Runtime.Caching.MemoryCache;

namespace VirtualAccountPortal.Shared.Services.Cache
{
    public class CacheService : ICacheService
    {
        private ObjectCache _memoryCache = MemoryCache.Default;

        public T GetData<T>(string key)
        {
            try
            {
                T item = (T)_memoryCache.Get(key);
                return item;
            }
            catch (CustomException e)
            {
                throw;
            }
        }

        public bool SetData<T>(string key, T value, DateTimeOffset expirationTime)
        {
            bool res = true;
            try
            {
                if (!string.IsNullOrEmpty(key))
                {
                    _memoryCache.Set(key, value, expirationTime);
                }
            }
            catch (CustomException e)
            {
                throw;
            }
            return res;
        }

        public object RemoveData(string key)
        {
            try
            {
                if (!string.IsNullOrEmpty(key))
                {
                    return _memoryCache.Remove(key);
                }
            }
            catch (CustomException e)
            {
                throw;
            }
            return false;
        }
    }
}