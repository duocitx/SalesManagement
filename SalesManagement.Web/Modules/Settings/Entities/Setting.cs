using DSoft.Data;

namespace Settings.Entities
{
    public class Setting : IEntity, IAuditable
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
