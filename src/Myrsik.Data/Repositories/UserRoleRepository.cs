using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Repositories
{
    public class UserRoleRepository : BaseRepository<UserRoles>, IUserRoleRepository
    {
        public UserRoleRepository(DataContext context) : base(context)
        { }
    }
}
