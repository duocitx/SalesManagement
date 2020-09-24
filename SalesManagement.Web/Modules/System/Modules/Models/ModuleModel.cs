namespace Modules.Models
{
    public class ModuleModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string Description { get; set; }
        public ModuleDpendency[] Dependencies { get; set; }
        public ModuleDpendency[] RequiredBy { get; set; }
        public bool Enabled { get; set; }
        public bool System { get; set; }
    }

    public class ModuleDpendency
    {
        public string Name { get; set; }
        public bool Enabled { get; set; }
    }
}
