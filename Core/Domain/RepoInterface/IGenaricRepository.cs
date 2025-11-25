using Domain.Model.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepoInterface
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity :BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync(TKey id);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllSpecAsync(Specification<TEntity, TKey> specification);
        Task<TEntity?> GetByIdSpecAsync(Specification<TEntity, TKey> specification);
        Task<int> TotalCount(Specification<TEntity, TKey> specification);
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task UpdateAsync(TEntity entity);
        Task<int> SaveChangesAsync();

    }
}
