using System.Collections.Generic;

namespace Translate.Models.ViewModels
{
    public class TranslateViewModel
    {
        public string Name { get; set; }
        public IDictionary<string, string> Values { get; set; }
    }
}
