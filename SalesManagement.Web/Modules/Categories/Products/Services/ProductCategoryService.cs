using DSoft.Data;
using Products.Entities;
using SalesManagement.Web.Data;

namespace Products.Services
{
    public class ProductCategoryService : BaseService<DataContext, ProductCategory, int>, IProductCategoryService
    {
        public ProductCategoryService(IRepository<DataContext, ProductCategory, int> repository) : base(repository)
        {
        }
    }
}
