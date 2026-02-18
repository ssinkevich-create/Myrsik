using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using Myrsik.Data.Common;

namespace Myrsik.Data.Interfaces
{
    public interface IBaseRepository<TModel> where TModel : class, IEntityBase, new()
    {
        IEnumerable<TModel> AllIncluding(params Expression<Func<TModel, object>>[] includeProperties);
        IEnumerable<TModel> GetAll();
        int Count();
        int Count(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties);

        TModel FindById(Guid id);
        TModel FindById(Guid id, params Expression<Func<TModel, object>>[] includeProperties);

        TModel GetSingle(Expression<Func<TModel, bool>> predicate);
        TModel GetSingle(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties);
        IEnumerable<TModel> FindBy(Expression<Func<TModel, bool>> predicate);
        IEnumerable<TModel> FindBy(Expression<Func<TModel, bool>> predicate, params Expression<Func<TModel, object>>[] includeProperties);


        IEnumerable<TModel> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount);
        IEnumerable<TModel> GetPagedList(RequestFilter filter, out int filteredCount, out int totalCount, params Expression<Func<TModel, object>>[] includeProperties);


        Expression<Func<TModel, bool>> Search(string searchTerm);

        void Add(TModel entity);
        void Update(TModel entity);
        void Delete(TModel entity);
        void DeleteWhere(Expression<Func<TModel, bool>> predicate);
        void Commit();
    }
}
