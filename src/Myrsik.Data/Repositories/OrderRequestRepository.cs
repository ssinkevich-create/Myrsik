using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using Microsoft.EntityFrameworkCore;

using Myrsik.Data.Models;
using Myrsik.Data.Common;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;
using Myrsik.Data.Extensions;

namespace Myrsik.Data.Repositories
{
    public class OrderRequestRepository : BaseRepository<OrderRequest>, IOrderRequestRepository
    {
        public OrderRequestRepository(DataContext context) : base(context)
        {

        }

        public override Expression<Func<OrderRequest, bool>> Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return x => true;

            var phoneTerm = searchTerm.Replace("+", "").Replace(" ", "");

            return x => x.Phone.Contains(searchTerm) || 
                        x.Phone.Contains(phoneTerm);
        }

        public override IQueryable<OrderRequest> Query()
        {
            return base.Query().Include(x => x.Product);
        }


        public virtual IEnumerable<OrderRequest> GetPagedList(OrderRequestFilter filter, out int count, params Expression<Func<OrderRequest, object>>[] includeProperties)
        {
            IQueryable<OrderRequest> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            if (filter.HideClosedItems)
            {
                query = query.Where(x => x.Status != OrderRequestStatus.Closed);
            }

            query = query.Where(Search(filter.Search));
            count = query.Count();

            return query.OrderBy(x => x.Status).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public virtual IEnumerable<OrderRequest> GetPagedList(OrderRequestFilter filter, out int filteredCount, out int totalCount)
        {
            IQueryable<OrderRequest> query = Query();

            if (filter.HideClosedItems)
            {
                query = query.Where(x => x.Status != OrderRequestStatus.Closed);
            }
            totalCount = query.Count();

            query = query.Where(Search(filter.Search));

            filteredCount = query.Count();

            return query.OrderBy(filter.SortBy, filter.SortDir).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public int RequestsCount()
        {
            IQueryable<OrderRequest> query = Query();

            query = query.Where(x => x.Status == OrderRequestStatus.New);

            return query.Count();
        }
    }
}
