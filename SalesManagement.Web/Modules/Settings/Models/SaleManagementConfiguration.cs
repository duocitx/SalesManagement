using DSoft.Configuration;
using DSoft.Configuration.Providers;
using System.Web.Configuration;

namespace Settings
{
    class SaleManagementConfiguration : BaseConfiguration
    {
        public static IConfigurationProvider CreateConfigurationProvider<TConfiguration>(string key)
            where TConfiguration : BaseConfiguration, new()
        {
            var provider = new SqlConfigurationProvider<string, TConfiguration>
            {
                ConnectionString = WebConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString,
                SchemaName = "System",
                TableName = "Settings",
                KeyColumnName = "Key",
                ColumnName = "Value",
                Key = key
            };
            return provider;
        }
    }
}
