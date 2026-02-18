using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using Myrsik.Data.Common;
using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;
using Myrsik.Data.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Myrsik.Data.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(DataContext context) :
            base(context)
        {

        }

        public override Expression<Func<Category, bool>> Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return x => true;

            return x => x.Name.Contains(searchTerm);
        }

        public override void Delete(Category entity)
        {
            entity.IsDeleted = true;
            
            Update(entity);
        }

        public override IEnumerable<Category> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount)
        {
            IQueryable<Category> query = Context.Categories.AsQueryable<Category>();

            query = query.Where(c => !c.IsDeleted);
            totalCount = query.Count(c => !c.IsDeleted);

            query = query.Where(Search(filter.Search));

            filteredCount = query.Count();
            
            return query.OrderBy(filter.SortBy, filter.SortDir).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public Category FindByUrl(String url, params Expression<Func<Category, object>>[] includeProperties)
        {
            url = url.ToLowerInvariant();

            IQueryable<Category> query = Query().Where(c => !c.IsDeleted);
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.FirstOrDefault(x => x.SeoUrl == url);
        }
    }
}
