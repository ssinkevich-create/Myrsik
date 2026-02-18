using Myrsik.Data.Models;

namespace Myrsik.Data.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User FindUser(string login, string password);
    }
}
