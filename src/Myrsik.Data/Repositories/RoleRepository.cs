using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Repositories
{
    public class RoleRepository : BaseRepository<Role>, IRoleRepository
    {
        public RoleRepository(DataContext context) :
            base(context)
         {

         }
    }
}
