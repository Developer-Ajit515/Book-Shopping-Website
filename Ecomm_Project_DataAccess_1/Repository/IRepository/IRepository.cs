using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Ecomm_Project_DataAccess_1.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        T Get(int id, string? includeProperties = null);

        T FirstOrDefault(Expression<Func<T, bool>> filter = null, string includeProperties = null);
        T GetFirstOrDefault(Expression<Func<T, bool>> filter, string includeProperties = null);
        IEnumerable<T> GetAll(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = null);
        void Remove(T entity);
        void Remove(int id);
        void RemoveRange(IEnumerable<T> entities);
        void Update(T entity);
    }
}
