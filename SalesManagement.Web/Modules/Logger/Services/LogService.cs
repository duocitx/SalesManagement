using DSoft.Data;
using Logger.Entities;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Logger.Services
{
    public class LogService : BaseService<DataContext, Log, long>, ILogService
    {
        public LogService(IManagerRepository<Log, long> repository) : base(repository)
        {
        }

        public void Log<T>(int user, string module, string table, string action, T oldValue, T newValue = null, string keys = "Id", string ignores = "CreatedAt,CreatedBy,UpdatedAt,UpdatedBy") where T : class
        {
            string[] propertyKeys = keys.Split(',');
            string[] propertyIgnores = ignores.Split(',');
            Log log = new Log();
            log.Action = action;
            log.TableName = table;
            log.ModuleName = module;
            log.UserId = user;
            log.ChangedTime = DateTime.Now;
            Repository.Add(log);
            if (oldValue == null)
            {
                return;
            }
            var properties = oldValue.GetType().GetProperties(BindingFlags.Public);
        }

        public void LogDelete<T>(int user, string module, string table, T value, string keys = "Id") where T : class
        {
            if (value == null)
            {
                return;
            }
            string[] propertyKeys = keys.Split(',');
            Log log = new Log();
            log.Action = LogActions.Delete;
            log.TableName = table;
            log.ModuleName = module;
            log.UserId = user;
            log.ChangedTime = DateTime.Now;
            Repository.Add(log);
            var properties = value.GetType().GetProperties(BindingFlags.Public).Where(p => propertyKeys.Contains(p.Name));
            List<string> primaryValues = new List<string>();

        }

        public void LogInsert<T>(int user, string module, string table, T value, string keys = "Id", string ignores = "CreatedAt,CreatedBy,UpdatedAt,UpdatedBy") where T : class
        {
            throw new NotImplementedException();
        }

        public void LogUpdate<T>(int user, string module, string table, T oldValue, T newValue, string keys = "Id", string ignores = "CreatedAt,CreatedBy,UpdatedAt,UpdatedBy") where T : class
        {
            throw new NotImplementedException();
        }
    }
}
