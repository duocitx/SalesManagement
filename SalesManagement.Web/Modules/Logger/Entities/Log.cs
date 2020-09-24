using DSoft.Data;
using System;

namespace Logger.Entities
{
    public class Log : BaseEntity<long>
    {
        public string ModuleName { get; set; }
        public string TableName { get; set; }
        public string Action { get; set; }
        public string Keys { get; set; }
        public DateTime ChangedTime { get; set; }
        public int UserId { get; set; }
    }
}
