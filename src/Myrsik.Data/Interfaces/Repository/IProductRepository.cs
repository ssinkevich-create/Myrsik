using Myrsik.Data.Common;
using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Myrsik.Data.Interfaces
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        void SaveFile(File entity);
        void UpdateStatus(IEnumerable<Guid> ids, ProductStatus status);

        IEnumerable<File> FilesByIds(IEnumerable<Guid> ids);
        IEnumerable<PeriodPrice> PeriodPricesByIds(IEnumerable<Guid> ids, Guid productId);
        void DeletePeriodPricesByIds(IEnumerable<Guid> ids);

        Product FindByUrl(String url, params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> FindByName(String url, params Expression<Func<Product, object>>[] includeProperties);

        IEnumerable<Product> GetPagedList(ProductsFilter filter, out int count, params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> GetPagedListForOrder(RequestFilter filter, out int filteredCount, out int totalCount, params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> GetGroupedPagedList(ProductsFilter filter, out int count, params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> AllGroupedIncluding(params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> AllGroupedIncluding(int count, params Expression<Func<Product, object>>[] includeProperties);
        IEnumerable<Product> AllGroupedIncluding(Guid category, params Expression<Func<Product, object>>[] includeProperties);
        Product FirstInGroup(Product product);
    }
}
