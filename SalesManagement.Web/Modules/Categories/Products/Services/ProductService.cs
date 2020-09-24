using DSoft.Data;
using Products.Entities;
using SalesManagement.Web.Data;
using System;
using System.Linq;

namespace Products.Services
{
    public class ProductService : BaseService<DataContext, Product, int>, IProductService
    {
        public ProductService(IRepository<DataContext, Product, int> repository) : base(repository)
        {
        }

        public bool IsCodeExists(int id, string code)
        {
            return Entities.Any(x => x.Id != id && x.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        }
    }
}
