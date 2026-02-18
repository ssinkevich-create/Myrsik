using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using Myrsik.Data.Common;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;
using Myrsik.Data.Extensions;

namespace Myrsik.Data.Repositories
{
    public abstract class BaseRepository<TModel> : IBaseRepository<TModel>
         where TModel : class, IEntityBase, new()
    {
        public DataContext Context { get; private set; }
        protected readonly DbSet<TModel> _dbSet;

        public BaseRepository(DataContext context)
        {
            Context = context;
            _dbSet = Context.Set<TModel>();
        }

        public virtual IQueryable<TModel> Query()
        {
            return _dbSet.AsQueryable<TModel>();
        }

        public virtual IEnumerable<TModel> GetAll()
        {
            return Query().AsEnumerable();
        }

        public virtual int Count()
        {
            return _dbSet.Count();
        }

        public virtual int Count(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.Where(predicate).Count();
        }

        public virtual IEnumerable<TModel> AllIncluding(params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.AsEnumerable();
        }

        public virtual TModel FindById(Guid id)
        {
            return Query().FirstOrDefault(x => x.Id == id);
        }

        public virtual TModel FindById(Guid id, params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.FirstOrDefault(x => x.Id == id);
        }


        public TModel GetSingle(Expression<Func<TModel, bool>> predicate)
        {
            return Query().FirstOrDefault(predicate);
        }

        public TModel GetSingle(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return query.Where(predicate).FirstOrDefault();
        }


        public virtual IEnumerable<TModel> FindBy(Expression<Func<TModel, bool>> predicate)
        {
            return Query().Where(predicate);
        }
        public IEnumerable<TModel> FindBy(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query.Where(predicate);
        }


        public virtual IEnumerable<TModel> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount)
        {
            IQueryable<TModel> query = Query();

            totalCount = query.Count();

            query = query.Where(Search(filter.Search));

            filteredCount = query.Count();
            
            return query.OrderBy(filter.SortBy, filter.SortDir).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public virtual IEnumerable<TModel> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount, params Expression<Func<TModel, object>>[] includeProperties)
        {
            IQueryable<TModel> query = Query();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            totalCount = query.Count();

            query = query.Where(Search(filter.Search));

            filteredCount = query.Count();

            return query.OrderBy(filter.SortBy, filter.SortDir).Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).AsEnumerable();
        }

        public virtual Expression<Func<TModel, bool>> Search(string searchTerm)
        {
            return x => true;
        }

        public virtual void Add(TModel entity)
        {
            EntityEntry dbEntityEntry = Context.Entry<TModel>(entity);
            _dbSet.Add(entity);

            Commit();
        }
        public virtual void Update(TModel entity)
        {
            EntityEntry dbEntityEntry = Context.Entry<TModel>(entity);
            dbEntityEntry.State = EntityState.Modified;

            Commit();
        }
        public virtual void Delete(TModel entity)
        {
            EntityEntry dbEntityEntry = Context.Entry<TModel>(entity);
            dbEntityEntry.State = EntityState.Deleted;

            Commit();
        }
        public virtual void DeleteWhere(Expression<Func<TModel, bool>> predicate)
        {
            IEnumerable<TModel> entities = _dbSet.Where(predicate);

            foreach (var entity in entities)
            {
                Context.Entry<TModel>(entity).State = EntityState.Deleted;
            }

            Commit();
        }
        public virtual void Commit()
        {
            try
            {
                Context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                throw;
            }
        }
    }
}
