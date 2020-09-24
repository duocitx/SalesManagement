using System.Collections.Generic;

namespace Translate
{
    internal static class DictionaryExtension
    {
        public static IDictionary<string, string> ConvertKeysToUpper(this IDictionary<string, string> source)
        {
            Dictionary<string, string> converted = new Dictionary<string, string>();
            foreach (var key in source.Keys)
            {
                converted.Add(key.ToUpper(), source[key]);
            }
            return converted;
        }
    }
}
