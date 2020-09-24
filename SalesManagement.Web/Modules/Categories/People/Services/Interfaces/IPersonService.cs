using DSoft.Data;
using People.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace People.Services
{
    public interface IPersonService : IService<Person, int>
    {
        string GenerateCode(string prefix);
        Person GetSaleStaff(int parentId);
        Task RemoveSaleStaff(int parentId, CancellationToken cancellationToken);
    }
}
