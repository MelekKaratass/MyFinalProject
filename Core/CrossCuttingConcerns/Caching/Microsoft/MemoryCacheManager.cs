using Core.Utilities.IoC;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Core.CrossCuttingConcerns.Caching.Microsoft
{
    public class MemoryCacheManager : ICacheManager
    {
        //Adapter Pattern : Bir sistemi kendi sistemimize uyarlamak için kullanırız. Bizim sistemimiz ICacheManager, Microsoft'un sistemi MemoryCache. Biz MemoryCache'i ICacheManager gibi kullanmak istiyoruz. O yüzden MemoryCache'i ICacheManager gibi kullanabilmek için MemoryCacheManager'ı yazıyoruz.
        IMemoryCache _memoryCache;
        public MemoryCacheManager()
        {
            //ServiceTool ile servis sağlayıcıya erişiyoruz. Çünkü MemoryCache'i kullanabilmek için servis sağlayıcıya ihtiyacımız var. ServiceTool ile servis sağlayıcıya erişiyoruz.
            _memoryCache = ServiceTool.ServiceProvider.GetService<IMemoryCache>();
        }
        public void Add(string key, object value, int duration)
        {
            _memoryCache.Set(key, value, TimeSpan.FromMinutes(duration));

        }

        public T Get<T>(string key)
        {
            return _memoryCache.Get<T>(key);
        }

        public object Get(string key)
        {
            return _memoryCache.Get(key);
        }


        public bool IsAdd(string key)
        {
            return _memoryCache.TryGetValue(key, out _);
        }

        public void Remove(string key)
        {
            _memoryCache.Remove(key);
        }


        //regex pattern ile cache silmek için
        //çalışma mantığı: MemoryCache'in EntriesCollection özelliği private olduğu için reflection ile erişiyoruz. EntriesCollection'daki tüm cache entry'leri alıyoruz. Daha sonra regex pattern ile eşleşen key'leri buluyoruz ve onları siliyoruz.
        //reflection 
        public void RemoveByPattern(string pattern)
        {
            var cacheEntriesCollectionDefinition = typeof(MemoryCache).GetProperty("EntriesCollection", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var cacheEntriesCollection = cacheEntriesCollectionDefinition.GetValue(_memoryCache) as dynamic;
            List<ICacheEntry> cacheCollectionValues = new List<ICacheEntry>();

            foreach (var cacheItem in cacheEntriesCollection)
            {
                ICacheEntry cacheItemValue = cacheItem.GetType().GetProperty("Value").GetValue(cacheItem, null);
                cacheCollectionValues.Add(cacheItemValue);
            }

            var regex = new Regex(pattern, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var keysToRemove = cacheCollectionValues.Where(d => regex.IsMatch(d.Key.ToString())).Select(d => d.Key).ToList();

            foreach (var key in keysToRemove)
            {
                _memoryCache.Remove(key);
            }
        }
    }
}
