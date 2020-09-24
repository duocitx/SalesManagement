using DSoft;
using DSoft.Dependency;
using Products.Services;

namespace Products
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IProductService, ProductService>();
            container.Register<IProductCategoryService, ProductCategoryService>();
        }
    }
}
