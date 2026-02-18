using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;
using Myrsik.Data.Common;
using Myrsik.Data.Extensions;

using Microsoft.EntityFrameworkCore;

namespace Myrsik.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(DataContext context) : base(context)
        { }


        public override IQueryable<User> Query()
        {
            return base.Query().Include(u => u.UserRoles).ThenInclude(r => r.Role);
        }

        public override void Delete(User entity)
        {
            entity.IsActive = false;
            entity.IsDeleted = true;
            Update(entity);
        }

        public User FindUser(string login, string password)
        {
            var query = Query().Where(x => x.IsActive && !x.IsDeleted);

            return query.FirstOrDefault(q => EF.Functions.Like(q.Login, login) && q.Password == password);
        }
    }
}
