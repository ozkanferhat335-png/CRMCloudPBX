using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using CrmPbxSuite.Core.Entities;

namespace CrmPbxSuite.Core.Interfaces.Repositories
{
    /// <summary>
    /// Generic Repository arayüzü - tüm CRUD operasyonlarını tanımlar.
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        T FirstOrDefault(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate);
        int Count(Expression<Func<T, bool>> predicate = null);

        int Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(int id);
        void SoftDelete(int id);
    }
}
