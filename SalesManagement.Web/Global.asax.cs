using DSoft.Barcode;
using DSoft.Data;
using DSoft.Dependency;
using DSoft.Globalization;
using DSoft.Web;
using DSoft.Web.Mvc;
using SalesManagement.Web.Controllers;
using SalesManagement.Web.Data;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace SalesManagement.Web
{
    public class Global : Application
    {
        protected override void Start(IEngine engine)
        {
            RouteTable.Routes.MapRoute("DefaultLanguage", "changelanguage", new { controller = "Home", action = "ChangeLanguage" }, new string[] { "SalesManagement.Web.Controllers" });
            RouteTable.Routes.MapRoute("Default", "{controller}/{action}/{id}", new { controller = "Home", action = "Index", id = UrlParameter.Optional }, new string[] { "SalesManagement.Web.Controllers" });
            //Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            //Thread.CurrentThread.CurrentUICulture = new CultureInfo("vi-VN");

            engine.Container.Register<IBarcode, Barcode>();
            engine.Container.Register(typeof(DataContext), typeof(DataContext), Lifetime.Scope);
            engine.Container.Register(typeof(IManagerRepository<>), typeof(ManagerRepository<>));
            engine.Container.Register(typeof(IManagerRepository<,>), typeof(ManagerRepository<,>));
            engine.Container.Register(typeof(IRepository<,>), typeof(Repository<,>));
            engine.Container.Register(typeof(IRepository<,,>), typeof(Repository<,,>));
            engine.Container.Register(typeof(IController), typeof(HomeController), "_homecontroller", Lifetime.Scope);

            engine.UseSqlResourceProvider(WebConfigurationManager.ConnectionStrings["GlobalizationConnection"].ConnectionString);
        }
    }
}