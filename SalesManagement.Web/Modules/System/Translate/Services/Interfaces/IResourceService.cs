using DSoft.Data;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Translate.Entities;

namespace Translate.Services
{
    public interface IResourceService : IService<Resource>
    {
        Task<IEnumerable<Resource>> Search(string query, CancellationToken cancellationToken = default);
        Task Remove(string name, CancellationToken cancellationToken = default);
        Task Update(Resource resource, CancellationToken cancellationToken = default);
    }
}
