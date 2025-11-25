using Domain.Model.Products;
using Domain.RepoInterface;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    public class GenaricRepository<TEntity, Tkey> : IGenaricRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        private readonly StoreDBContext context;

        public GenaricRepository(StoreDBContext context) 
        {
            this.context = context;
        }
        public async Task AddAsync(TEntity entity)
        {
            await context.Set<TEntity>().AddAsync(entity);

        }

        public void Delete(TEntity entity)
        {
            context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await context.Set<TEntity>().ToListAsync();
        }


        public async Task<TEntity?> GetByIdAsync(Tkey id)
        {
            return await context.Set<TEntity>().FindAsync(id);
        }


        public void Update(TEntity entity)
        {
            context.Set<TEntity>().Update(entity);
        }
        public async Task<IEnumerable<TEntity>> GetAllSpecAsync(Specification<TEntity, Tkey> specification)
        {

            return await SpecificationEvaluator.CreateQuery(context.Set<TEntity>(), specification).ToListAsync();
        }
        public async Task<TEntity?> GetByIdSpecAsync(Specification<TEntity, Tkey> specification)
        {
            return await SpecificationEvaluator.CreateQuery(context.Set<TEntity>(),specification).FirstOrDefaultAsync();
        }

        public async Task<int> TotalCount(Specification<TEntity, Tkey> specification)
        {
            return await SpecificationEvaluator.CreateQuery(context.Set<TEntity>(), specification).CountAsync();
        }
        public async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await context.Set<TEntity>()
                        .Where(predicate)
                        .ToListAsync();
        }
        public async Task UpdateAsync(TEntity entity)
        {
            context.Set<TEntity>().Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }

    }
}
