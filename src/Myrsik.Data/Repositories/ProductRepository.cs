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
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        private readonly IIdentificationService _identificationService;

        public ProductRepository(DataContext context, IIdentificationService identificationService) : base(context)
        {
            _identificationService = identificationService;
        }

        public override IQueryable<Product> Query()
        {
            return base.Query().Where(x => !x.IsDeleted);
        }

        public override Expression<Func<Product, bool>> Search(string searchTerm)
        {
            if (String.IsNullOrEmpty(searchTerm))
                return p => true;

            return p => 
                p.Name.Contains(searchTerm) ||
                      p.Category.Name.Contains(searchTerm) ||
                      p.Manufacturer.Contains(searchTerm) ||
                      p.Id.ToString().Contains(searchTerm);
        }

        public override void Delete(Product entity)
        {
            entity.IsDeleted = true;
            Update(entity);
        }

        public void SaveFile(File entity)
        {
            entity.UploadedById = _identificationService.GetUserId();
            Context.Files.Add(entity);
            Commit();
        }

        public void UpdateStatus(IEnumerable<Guid> ids, ProductStatus status)
        {
            IQueryable<Product> query = Query();
            foreach (var product in query.Where(p => ids.Contains(p.Id)))
            {
                product.Status = status;
            }
            Commit();
        }

        public override Product FindById(Guid id)
        {
            return base.Query().FirstOrDefault(x => x.Id == id);
        }

        public override Product FindById(Guid id, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = base.Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<File> FilesByIds(IEnumerable<Guid> ids)
        {
            return Context.Files.Where(x => ids.Contains(x.Id)).OrderBy(x => x.Order).ToList();
        }

        public IEnumerable<PeriodPrice> PeriodPricesByIds(IEnumerable<Guid> ids, Guid productId)
        {
            return Context.PeriodPrices.Where(x => ids.Contains(x.Id) && x.ProductId.HasValue && x.ProductId.Value == productId).ToList();
        }

        public void DeletePeriodPricesByIds(IEnumerable<Guid> ids)
        {
            var entintiesToRemove = Context.PeriodPrices.Where(x => ids.Contains(x.Id));
            Context.PeriodPrices.RemoveRange(entintiesToRemove);
            Commit();
        }

        public virtual IEnumerable<Product> GetPagedList(ProductsFilter filter, out int count, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            query = query.Where(x => !x.Category.IsDeleted);

            if (filter.Category.Any())
            {
                query = query.Where(x => filter.Category.Any(c => c.Equals(x.Category.SeoUrl)));
            }

            if (filter.Manufacturer.Any())
            {
                query = query.Where(x => filter.Manufacturer.Any(c => c.Equals(x.Manufacturer)));
            }

            query = query.Where(Search(filter.Query));
            count = query.Count();

            if (filter.SortBy == "")
            {
                //query = query.OrderBy(x => x.Prices);
            }

            return query.OrderBy(x => x.Status).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public virtual IEnumerable<Product> GetGroupedPagedList(ProductsFilter filter, out int count, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            if (filter.Category.Any())
            {
                query = query.Where(x => filter.Category.Any(c => c.Equals(x.Category.SeoUrl)));
            }

            if (filter.Manufacturer.Any())
            {
                query = query.Where(x => filter.Manufacturer.Any(c => c.Equals(x.Manufacturer)));
            }

            query = query.Where(Search(filter.Query));

            var list = query.Where(x => !x.Category.IsDeleted).ToArray();
            query = list.GroupBy(x => x.ProductGroup ?? "ALL").SelectMany(gr => gr.Key != "ALL" ? gr.Where(x => x.SeoUrl == x.ProductGroup).Take(1) : gr.Where(x => true)).AsQueryable();

            count = query.Count();

            if (filter.SortBy == "")
            {
                //query = query.OrderBy(x => x.Prices);
            }

            var result = query.AsEnumerable();
            foreach (var item in result)
            {
                item.GroupStatus = StatusForGroup(item);
            }
            result = result.OrderBy(x => x.GroupStatus).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
            return result;
        }

        public virtual IEnumerable<Product> AllGroupedIncluding(params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            var productsArray = query.ToArray();
            query = productsArray.GroupBy(x => x.ProductGroup ?? "ALL").SelectMany(gr => gr.Key != "ALL" ? gr.Where(x => x.SeoUrl == x.ProductGroup).Take(1) : gr.Where(x => true))
                .AsQueryable();

            var result = query.AsEnumerable();
            foreach (var item in result)
            {
                item.GroupStatus = StatusForGroup(item);
            }
            return result;
        }

        public virtual IEnumerable<Product> AllGroupedIncluding(int count, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            var productsArray = query.ToArray();
            query = productsArray.GroupBy(x => x.ProductGroup ?? "ALL").SelectMany(gr => gr.Key != "ALL" ? gr.Where(x => x.SeoUrl == x.ProductGroup).Take(1) : gr.Where(x => true))
                .AsQueryable();
            if (count > 0)
            {
                query = query.OrderBy(x => Guid.NewGuid()).Take(count);
            }
            
            var result = query.ToList();
            foreach (var item in result)
            {
                item.GroupStatus = StatusForGroup(item);
            }
            return result;
        }

        public virtual IEnumerable<Product> AllGroupedIncluding(Guid categoryId, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            query = query.Where(x => x.CategoryId == categoryId);
            var productsArray = query.ToArray();
            query = productsArray.GroupBy(x => x.ProductGroup ?? "ALL").SelectMany(gr => gr.Key != "ALL" ? gr.Where(x => x.SeoUrl == x.ProductGroup).Take(1) : gr.Where(x => true)).AsQueryable();
            
            var result = query.ToList();
            foreach (var item in result)
            {
                item.GroupStatus = StatusForGroup(item);
            }
            return result;
        }


        public virtual IEnumerable<Product> GetPagedListForOrder(RequestFilter filter, out int filteredCount, out int totalCount, params Expression<Func<Product, object>>[] includeProperties)
        {
            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            query = query.Where(x => !x.Category.IsDeleted);

            var productInOrders = Context.Orders.Include(x => x.Items).Where(x => x.Status == OrderStatus.Active).SelectMany(x => x.Items.Where(od => !od.EndDate.HasValue).Select(od => od.ProductId)).ToList();
            query = query.Where(x => !productInOrders.Contains(x.Id));

            totalCount = query.Count();
            query = query.Where(Search(filter.Search));
            filteredCount = query.Count();

            return query.OrderBy(x => x.Status).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public Product FindByUrl(String url, params Expression<Func<Product, object>>[] includeProperties)
        {
            url = url.ToLowerInvariant();

            IQueryable<Product> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            var product = query.FirstOrDefault(x => x.SeoUrl == url);
            if (product != null)
            {
                product.GroupStatus = StatusForGroup(product);
            }
            return product;
        }

        public IEnumerable<Product> FindByName(String name, params Expression<Func<Product, object>>[] includeProperties)
        {
            name = name.ToLowerInvariant();
            IQueryable<Product> query = Query().Where(p => p.Name.ToLower() == name);

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return query.AsEnumerable();
        }

        private ProductStatus StatusForGroup(Product product)
        {
            if (!String.IsNullOrEmpty(product.ProductGroup))
            {
                return Query().Include(p => p.Category).Where(x => !x.Category.IsDeleted).Where(x => x.ProductGroup == product.ProductGroup).OrderBy(x => x.Status).First().Status;
            }
            
            return product.Status;
        }

        public Product FirstInGroup(Product product)
        {
            var res = Query().Include(p => p.Category).Where(x => !x.Category.IsDeleted).Where(x => x.ProductGroup == product.ProductGroup).OrderBy(x => x.Status).First();

            return res;
        }
    }
}
