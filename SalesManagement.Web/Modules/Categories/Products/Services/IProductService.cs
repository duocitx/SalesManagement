using DSoft.Data;
using Products.Entities;

namespace Products.Services
{
    public interface IProductService : IService<Product, int>
    {
        bool IsCodeExists(int id, string code);
    }
}
