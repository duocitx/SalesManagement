using DSoft.Data;
using System.Data.Entity;
using System.Data.Entity.Migrations;

namespace SalesManagement.Web.Data
{
    public sealed class Configuration : DbMigrationsConfiguration<DataContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "SalesManagement.Web.Data.DataContext";
        }

        protected override void Seed(DataContext context)
        {
        }
    }

    public class DataContextInitializer : MigrateDatabaseToLatestVersion<DataContext, Configuration>
    {
    }

    public class DataContext : TrackerDatabaseContext, IDatabaseContext
    {
        public DataContext() : base("name=DefaultConnection")
        {
        }

        protected override void OnInitialize()
        {
#if DEBUG
            Database.SetInitializer(new DataContextInitializer());
#else
            Database.SetInitializer(new DataContextInitializer());
#endif
        }
    }
}
