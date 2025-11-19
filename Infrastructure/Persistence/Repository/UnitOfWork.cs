using Domain.Model.Products;
using Domain.RepoInterface;
using Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDBContext context;

        public UnitOfWork(StoreDBContext context)
        {
            this.context = context;
        }
        private readonly Dictionary<string,object> repository = [];
        public IGenaricRepository<TEntity, Tkey> Repository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var TypeName = typeof(TEntity).Name;
            if (repository.ContainsKey(TypeName))
            {
                return (IGenaricRepository<TEntity,Tkey>)repository[TypeName];
            }
            else
            {
                var repo=new GenaricRepository<TEntity, Tkey>(context);
                repository[TypeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }

    }
}
