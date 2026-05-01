namespace WebP.Utils
{
    public class CacheManager<Tkey, Tvalue>
    {
        private readonly Dictionary<Tkey, Tvalue> _cache = new();
        public void Add(Tkey key, Tvalue value)
        {
            _cache[key] = value;
        }
        public bool TryGetValue(Tkey key, out Tvalue value)
        {
            return _cache.TryGetValue(key, out value);
        }
        public void Remove(Tkey key)
        {
            _cache.Remove(key);
        }
        public void Clear()
        {
            _cache.Clear();
        }
        public List<Tvalue> GetAllValues()
        {
            return _cache.Values.ToList();
        }
    }
}
