using System.Collections.Generic;

namespace Caenos.CaenosRelics
{
    /// <summary>
    /// Caches key → localized text pairs for quick reuse.
    /// </summary>
    public static class LocalizationCache
    {
        private static readonly Dictionary<string, string> _cache = new();

        public static void Add(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            _cache[key] = value;
        }

        public static bool TryGet(string key, out string value)
        {
            return _cache.TryGetValue(key, out value);
        }

        public static void Clear()
        {
            _cache.Clear();
        }
    }
}
