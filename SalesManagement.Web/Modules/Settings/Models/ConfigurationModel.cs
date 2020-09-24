using System.Collections.Generic;

namespace Settings.Models
{
    public class ConfigurationModel
    {
        public Company Company { get; set; }
        public IList<LanguageModel> Languages { get; set; }
    }

    public class LanguageModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
    }
}
