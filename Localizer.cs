using System.Collections.Generic;
using Jotunn.Entities;   // CustomLocalization
using Jotunn.Managers;  // LocalizationManager

namespace Caenos.CaenosRelics
{
    public static class Localizer
    {
        private static readonly Dictionary<string, string> _strings = new();

        // Jötunn: get (or create) this mod's CustomLocalization instance
        private static CustomLocalization Loc => LocalizationManager.Instance.GetLocalization();

        public static void AddTranslation(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;

            _strings[key] = value;
            LocalizationCache.Add(key, value);
            Loc.AddTranslation("English", key, value);
        }

        public static void AddBulk(IDictionary<string, string> dict)
        {
            if (dict == null || dict.Count == 0) return;

            foreach (var kv in dict)
            {
                if (string.IsNullOrEmpty(kv.Key)) continue;
                _strings[kv.Key] = kv.Value;
                LocalizationCache.Add(kv.Key, kv.Value);
                Loc.AddTranslation("English", kv.Key, kv.Value);
            }
        }

        public static void Clear()
        {
            _strings.Clear();
            LocalizationCache.Clear();
        }
    }
}
