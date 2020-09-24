using DSoft.Data;
using Logger.Entities;

namespace Logger.Services
{
    public interface ILogService : IService<Log, long>
    {
        void LogDelete<T>(int user, string module, string table, T value, string keys = "Id") where T : class;
        void LogInsert<T>(int user, string module, string table, T value, string keys = "Id", string ignores = "CreatedAt,CreatedBy,UpdatedAt,UpdatedBy") where T : class;
        void LogUpdate<T>(int user, string module, string table, T oldValue, T newValue, string keys = "Id", string ignores = "CreatedAt,CreatedBy,UpdatedAt,UpdatedBy") where T : class;
    }
}
