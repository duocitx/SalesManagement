namespace Logger.Entities
{
    public class LogDetail
    {
        public long LogId { get; set; }
        public string ColumnName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
    }
}
