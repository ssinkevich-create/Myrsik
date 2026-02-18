using System;
using System.Linq;
using System.Collections.Generic;

using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;

using Microsoft.EntityFrameworkCore;



namespace Myrsik.Data.Repositories
{
    public class OrderCommentRepository : BaseRepository<OrderComment>, IOrderCommentRepository
    {
        public OrderCommentRepository(DataContext context) :
            base(context)
         {

         }

        public override IQueryable<OrderComment> Query()
        {
            return base.Query().Include(x => x.User);
        }

        public IEnumerable<OrderComment> GetAll(Guid orderId)
        {
            return Query().Where(x => x.OrderId == orderId).OrderByDescending(x => x.CreatedDate);
        }
    }
}
