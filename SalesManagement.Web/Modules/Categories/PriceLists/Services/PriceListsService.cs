using DSoft;
using DSoft.Data;
using People.Entities;
using People.Services;
using PriceLists.Entities;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using PriceListsEntity = PriceLists.Entities.PriceLists;

namespace PriceLists.Services
{
    public class PriceListsService : BaseService<DataContext, PriceListsEntity, int>, IPriceListsService
    {
        [Inject]
        protected IManagerRepository<PriceListsItem> itemRepository;
        [Inject]
        protected IPersonService personService;

        public PriceListsService(IRepository<DataContext, PriceListsEntity, int> repository) : base(repository)
        {
        }

        public async Task Add(PriceListsEntity priceLists, IEnumerable<PriceListsItem> products, IEnumerable<Person> people, CancellationToken cancellationToken)
        {
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                priceLists.Code = GenerateCode();

                Repository.Add(priceLists);

                if (products != null)
                {
                    foreach (var product in products)
                    {
                        product.PriceListsCode = priceLists.Code;
                        itemRepository.Add(product);
                    }
                }

                if (priceLists.Activated && people != null)
                {
                    foreach (var person in people)
                    {
                        person.PriceListsCode = priceLists.Code;
                        await personService.Update(cancellationToken, person, nameof(person.PriceListsCode));
                    }
                }

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public async Task Update(PriceListsEntity priceLists, IEnumerable<PriceListsItem> products, IEnumerable<Person> people, CancellationToken cancellationToken)
        {
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                Repository.Update(priceLists,
                    nameof(priceLists.Title),
                    nameof(priceLists.Activated),
                    nameof(priceLists.UpdatedAt),
                    nameof(priceLists.UpdatedBy));

                var newEntity = await Repository.Single(cancellationToken, priceLists.Id);

                var productCodes = products != null ? products.Select(p => p.ProductCode) : new string[0];
                var productDeleted = itemRepository.Search(x => x.PriceListsCode == newEntity.Code && !productCodes.Contains(x.ProductCode));
                foreach (var item in productDeleted)
                {
                    itemRepository.Remove(item);
                }

                if (products != null)
                {
                    foreach (var product in products)
                    {
                        product.PriceListsCode = newEntity.Code;
                        await itemRepository.AddOrUpdate(cancellationToken, product,
                            nameof(product.SaleOff),
                            nameof(product.Discount),
                            nameof(product.UnitPrice));
                    }
                }

                var customerCodes = priceLists.Activated || people == null ? new string[0] : people.Select(p => p.Code);
                var customerDeleted = personService.Search(x => x.PriceListsCode == newEntity.Code && !customerCodes.Contains(x.Code));
                foreach (var item in customerDeleted)
                {
                    item.PriceListsCode = string.Empty;
                    await personService.Update(cancellationToken, item, nameof(item.PriceListsCode));
                }

                if (priceLists.Activated && people != null)
                {
                    foreach (var person in people)
                    {
                        person.PriceListsCode = newEntity.Code;
                        await personService.Update(cancellationToken, person, nameof(person.PriceListsCode));
                    }
                }

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public IList<PriceListsItem> GetItems(string code)
        {
            return itemRepository.Search(x => x.PriceListsCode == code).OrderBy(x => x.ProductCode).ToList();
        }

        public override async Task Remove(int id, CancellationToken cancellationToken)
        {
            var entity = await Repository.Single(cancellationToken, id);
            if (entity != null)
            {
                await Remove(entity, cancellationToken);
            }
        }

        public override async Task Remove(PriceListsEntity entity, CancellationToken cancellationToken)
        {
            if (entity == null)
            {
                return;
            }
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var items = itemRepository.Search(x => x.PriceListsCode == entity.Code);
                foreach (var item in items)
                {
                    itemRepository.Remove(item);
                }

                var customerDeleted = personService.Search(x => x.PriceListsCode == entity.Code);
                foreach (var item in customerDeleted)
                {
                    item.PriceListsCode = string.Empty;
                    await personService.Update(cancellationToken, item, nameof(item.PriceListsCode));
                }

                Repository.Remove(entity);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        private string GenerateCode()
        {
            string prefix = $"BG{DateTime.Now.ToString("yyyyMM")}";
            var lastIndex = Entities.Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .FirstOrDefault();
            if (lastIndex == default(PriceListsEntity))
            {
                return $"{prefix}001";
            }
            int index = int.Parse(lastIndex.Code.Replace(prefix, string.Empty)) + 1;
            return $"{prefix}{index.ToString("D3")}";
        }
    }
}
