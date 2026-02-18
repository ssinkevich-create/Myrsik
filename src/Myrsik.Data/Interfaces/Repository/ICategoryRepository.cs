using System;
using System.Linq.Expressions;

using Myrsik.Data.Models;

namespace Myrsik.Data.Interfaces
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Category FindByUrl(String url, params Expression<Func<Category, object>>[] includeProperties);
    }
}
