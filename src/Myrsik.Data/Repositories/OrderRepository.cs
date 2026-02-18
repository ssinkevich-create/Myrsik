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
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Myrsik.Data.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(DataContext context) : base(context)
        {

        }

        public override IQueryable<Order> Query()
        {
            return base.Query()
                .Include(x => x.Customer)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .ThenInclude(x => x.Prices)
                .Include(x => x.Items)
                .ThenInclude(x => x.Intervals)
                .Include(x => x.Comments)
                .ThenInclude(x => x.User)
                .Include(x => x.Items)
                .ThenInclude(x => x.ProductPrices);
        }

        public override Expression<Func<Order, bool>> Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return x => true;

            searchTerm = searchTerm.Trim();
            var phoneTerm = searchTerm.Replace("+", "").Replace(" ", "");

            return x => x.ShortId.ToString().Contains(searchTerm) ||
                        x.Customer.LastName.Contains(searchTerm) ||
                        x.Customer.FirstName.Contains(searchTerm) ||
                        x.Customer.Phone.Contains(searchTerm) ||
                        x.Customer.Phone.Contains(phoneTerm) ||
                        x.Customer.SecondaryPhone.Contains(searchTerm) ||
                        x.Customer.SecondaryPhone.Contains(phoneTerm) ||
                        x.Items.Any(p => p.Product.Name.Contains(searchTerm));
        }

        public override Order FindById(Guid id)
        {
            IQueryable<Order> query = Query();

            return query.FirstOrDefault(x => x.Id == id);
        }

        public override Order FindById(Guid id, params Expression<Func<Order, object>>[] includeProperties)
        {
            IQueryable<Order> query = Query();

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<PeriodPrice> PeriodPricesForOrder(Guid orderId)
        {
            return Context.PeriodPrices.Where(x => x.OrderDetailsId.HasValue && x.OrderDetailsId.Value == orderId).ToList();
        }

        public IEnumerable<Order> OrdersForCustomer(Guid customerId)
        {
            return Query().Where(x => x.CustomerId == customerId).OrderByDescending(x => x.CreatedDate).ToList();
        }

        public IEnumerable<Order> OrdersForProduct(Guid productId)
        {
            return Query().Where(x => x.Items.Any(it => it.ProductId == productId)).OrderByDescending(x => x.CreatedDate).ToList();
        }

        public IEnumerable<OrderDetails> OrderDetailsForProduct(Guid productId)
        {
            return Context.OrderDetails.Include(x => x.Intervals).Where(x => x.ProductId == productId).ToList();
        }

        public override void Add(Order entity)
        {
            base.Add(entity);

            var productIds = entity.Items.Select(it => it.ProductId).ToList();
            var prices = Context.PeriodPrices.Where(p => p.ProductId.HasValue && productIds.Contains(p.ProductId.Value)).ToList();

            foreach (var item in entity.Items)
            {
                Context.OrderProductPrices.AddRange(prices.Where(pr => pr.ProductId.Value == item.ProductId).Select(pr => new OrderProductPrice
                {
                    Id = Guid.NewGuid(),
                    Period = pr.Period,
                    PeriodType = pr.PeriodType,
                    Price = pr.Price,
                    OrderDetailsId = item.Id
                }));
            }

            Commit();
        }

        //public override void Update(Order entity)
        //{
        //    EntityEntry dbEntityEntry = Context.Entry<Order>(entity);
        //    dbEntityEntry.State = EntityState.Modified;

        //    foreach (var item in entity.Items)
        //    {
        //        EntityEntry dbItem = Context.Entry<OrderDetails>(item);
        //        dbItem.State = EntityState.Modified;
        //    }

        //    Commit();
        //}

        public override IEnumerable<Order> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount)
        {
            IQueryable<Order> query = Query().Where(x => x.Status == OrderStatus.Active);

            totalCount = query.Count();

            query = query.Where(Search(filter.Search));

            filteredCount = query.Count();

            if (filter.SortBy.ToLower() == "expiration")
            {
                var ordersList = query.AsEnumerable();
                if (filter.SortDir.ToLower() == "desc")
                {
                    ordersList = ordersList.OrderByDescending(x => x.Items.Any(it => !it.EndDate.HasValue) ? x.Items.Where(it => !it.EndDate.HasValue).Min(it => it.ExpirationDate) : x.Items.Max(it => it.ExpirationDate));
                }
                else
                {
                    ordersList = ordersList.OrderBy(x => x.Items.Any(it => !it.EndDate.HasValue) ? x.Items.Where(it => !it.EndDate.HasValue).Min(it => it.ExpirationDate) : x.Items.Max(it => it.ExpirationDate));
                }

                return ordersList
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToList();

            }
            else if (filter.SortBy.ToLower() == "items")
            {
                if (filter.SortDir.ToLower() == "desc")
                {
                    query = query.OrderByDescending(x => String.Join("<br/>", x.Items.Select(p => p.Product.Name)));
                }
                else
                {
                    query = query.OrderBy(x => String.Join("<br/>", x.Items.Select(p => p.Product.Name)));
                }

                return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
            }
            else
            {
                query = query.OrderBy(filter.SortBy, filter.SortDir);

                return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
            }
        }

        public Order GetActiveOrder(Guid productId)
        {
            var lastOrder = OrdersForProduct(productId).OrderByDescending(x => x.CreatedDate).FirstOrDefault();
            if (lastOrder != null)
            {
                if (lastOrder.Items.Any(it => it.ProductId == productId && !it.EndDate.HasValue))
                {
                    return lastOrder;
                }
            }

            return null;
        }

        public void Close(Order order)
        {
            order.Status = OrderStatus.Closed;
            foreach (var details in order.Items)
            {
                var activeOrder = GetActiveOrder(details.Product.Id);
                if (activeOrder == null)
                {
                    details.Product.Status = ProductStatus.Available;
                }
            }
            Update(order);
        }

        public override void Delete(Order entity)
        {
            foreach (var item in entity.Items)
            {
                foreach (var period in item.Intervals)
                {
                    Context.Entry(period).State = EntityState.Deleted;
                }

                item.Product.Status = ProductStatus.Available;
                Context.Entry(item.Product).State = EntityState.Modified;
                Context.Entry(item).State = EntityState.Deleted;
            }

            foreach (var comment in entity.Comments)
            {
                Context.Entry(comment).State = EntityState.Deleted;
            }

            Context.Entry(entity).State = EntityState.Deleted;

            Commit();
        }

        public OrderDetails FindDetailsById(Guid id)
        {
            return Context.OrderDetails.Include(x => x.Intervals)
                .Include(x => x.ProductPrices)
                .Include(x => x.Product).Where(x => x.Id == id).FirstOrDefault();
        }

        public void DeleteProductFromOrder(OrderDetails details)
        {
            foreach (var period in details.Intervals)
            {
                Context.Entry(period).State = EntityState.Deleted;
            }

            Context.Entry(details).State = EntityState.Deleted;

            foreach (var pr in details.ProductPrices)
            {
                Context.Entry(pr).State = EntityState.Deleted;
            }

            var activeOrder = GetActiveOrder(details.Product.Id);
            if (activeOrder == null || activeOrder.Items.Any(x => x.Id == details.Id))
            {
                details.Product.Status = ProductStatus.Available;
                Context.Entry(details.Product).State = EntityState.Modified;
            }

            Commit();
        }

        /// <summary>
        /// Return true if all products available
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public bool CheckProductsStatus(IEnumerable<Guid> ids)
        {
            var productInOrders = Context.Orders.Include(x => x.Items).Where(x => x.Status == OrderStatus.Active).SelectMany(x => x.Items.Where(od => !od.EndDate.HasValue).Select(od => od.ProductId)).ToList();
            return !ids.Any(x => productInOrders.Contains(x));
        }

        //public virtual IEnumerable<OrderRequest> GetPagedList(RequestFilter filter, out int count, params Expression<Func<OrderRequest, object>>[] includeProperties)
        //{
        //    IQueryable<OrderRequest> query = Query();
        //    foreach (var includeProperty in includeProperties)
        //    {
        //        query = query.Include(includeProperty);
        //    }


        //    query = query.Where(Search(filter.Search));
        //    count = query.Count();

        //    if (filter.SortBy == "")
        //    {
        //        //query = query.OrderBy(x => x.Prices);
        //    }

        //    return query.OrderBy(x => x.Status).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        //}
    }
}
