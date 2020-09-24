using DSoft.Data;
using People.Entities;
using PriceLists.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PriceListsEntity = PriceLists.Entities.PriceLists;

namespace PriceLists.Services
{
    public interface IPriceListsService : IService<PriceListsEntity, int>
    {
        Task Add(PriceListsEntity priceLists, IEnumerable<PriceListsItem> products, IEnumerable<Person> people, CancellationToken cancellationToken);
        Task Update(PriceListsEntity priceLists, IEnumerable<PriceListsItem> products, IEnumerable<Person> people, CancellationToken cancellationToken);
        Task Remove(int id, CancellationToken cancellationToken);
        Task Remove(PriceListsEntity entity, CancellationToken cancellationToken);
        IList<PriceListsItem> GetItems(string code);
    }
}
