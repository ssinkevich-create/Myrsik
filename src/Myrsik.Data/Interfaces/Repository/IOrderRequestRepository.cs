using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Models;
using Myrsik.Data.Common;

namespace Myrsik.Data.Interfaces
{
    public interface IOrderRequestRepository : IBaseRepository<OrderRequest>
    {
        IEnumerable<OrderRequest> GetPagedList(OrderRequestFilter filter, out int filteredCount, out int totalCount);

        int RequestsCount();
    }
}
