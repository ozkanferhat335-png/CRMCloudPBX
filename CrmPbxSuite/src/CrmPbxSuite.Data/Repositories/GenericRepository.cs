using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Dapper;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Repositories;
using CrmPbxSuite.Data.Context;

namespace CrmPbxSuite.Data.Repositories
{
    /// <summary>
    /// Generic Repository implementasyonu - Dapper kullanır.
    /// </summary>
    public abstract class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly DatabaseContext _context;
        protected abstract string TableName { get; }

        protected GenericRepository(DatabaseContext context)
        {
            _context = context;
        }

        public virtual T GetById(int id)
        {
            using (var conn = _context.GetConnection())
            {
                return conn.QueryFirstOrDefault<T>(
                    $"SELECT * FROM {TableName} WHERE Id = @Id AND IsDeleted = 0", new { Id = id });
            }
        }

        public virtual IEnumerable<T> GetAll()
        {
            using (var conn = _context.GetConnection())
            {
                return conn.Query<T>($"SELECT * FROM {TableName} WHERE IsDeleted = 0 ORDER BY Id DESC");
            }
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            // For complex queries, override in derived classes
            return GetAll().Where(predicate.Compile());
        }

        public virtual T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return GetAll().FirstOrDefault(predicate.Compile());
        }

        public virtual bool Any(Expression<Func<T, bool>> predicate)
        {
            return GetAll().Any(predicate.Compile());
        }

        public virtual int Count(Expression<Func<T, bool>> predicate = null)
        {
            if (predicate == null)
            {
                using (var conn = _context.GetConnection())
                {
                    return conn.ExecuteScalar<int>($"SELECT COUNT(*) FROM {TableName} WHERE IsDeleted = 0");
                }
            }
            return GetAll().Count(predicate.Compile());
        }

        public abstract int Add(T entity);

        public virtual void AddRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                Add(entity);
        }

        public abstract void Update(T entity);

        public virtual void Delete(int id)
        {
            using (var conn = _context.GetConnection())
            {
                conn.Execute($"DELETE FROM {TableName} WHERE Id = @Id", new { Id = id });
            }
        }

        public virtual void SoftDelete(int id)
        {
            using (var conn = _context.GetConnection())
            {
                conn.Execute(
                    $"UPDATE {TableName} SET IsDeleted = 1, UpdatedAt = @UpdatedAt WHERE Id = @Id",
                    new { Id = id, UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
            }
        }
    }
}
