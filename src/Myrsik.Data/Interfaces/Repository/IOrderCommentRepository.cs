using System;
using System.Collections.Generic;

using Myrsik.Data.Models;

namespace Myrsik.Data.Interfaces
{
    public interface IOrderCommentRepository : IBaseRepository<OrderComment>
    {
        IEnumerable<OrderComment> GetAll(Guid orderId);
    }
}
