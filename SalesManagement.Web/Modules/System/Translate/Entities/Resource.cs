using DSoft.Data;

namespace Translate.Entities
{
    public class Resource : IEntity
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Culture { get; set; }
    }
}
