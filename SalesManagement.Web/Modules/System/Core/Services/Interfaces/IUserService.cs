using Core.Entities;
using DSoft.Data;
using DSoft.Web.Security;
using System.Threading.Tasks;

namespace Core.Services
{
    public interface IUserService : IService<User, int>
    {
        /// <summary>
        /// Lấy thông tin người dùng theo tên đăng nhập.
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        User Find(string account);

        /// <summary>
        /// Lấy thông tin người dùng
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<UserData> GetUserData(int id, string token);
    }
}
