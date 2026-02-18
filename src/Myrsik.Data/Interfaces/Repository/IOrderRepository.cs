using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Models;

namespace Myrsik.Data.Interfaces
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        IEnumerable<PeriodPrice> PeriodPricesForOrder(Guid orderId);

        IEnumerable<Order> OrdersForCustomer(Guid customerId);
        IEnumerable<Order> OrdersForProduct(Guid productId);

        Order GetActiveOrder(Guid productId);
        OrderDetails FindDetailsById(Guid detailsId);
        IEnumerable<OrderDetails> OrderDetailsForProduct(Guid productId);
        void DeleteProductFromOrder(OrderDetails details);

        void Close(Order order);
        bool CheckProductsStatus(IEnumerable<Guid> ids);
    }
}
