using Domain.Model.Products;
using Domain.RepoInterface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,Tkey>(IQueryable<TEntity> inputQuery, Specification<TEntity, Tkey> specification) where TEntity :BaseEntity<Tkey>
        {
            var query = inputQuery;
            if(specification.Creteria is not null)
            {
                query=query.Where(specification.Creteria);
            }

            if(specification.OrderBy is not null)
            {
                query=query.OrderBy(specification.OrderBy);
            }
            if(specification.OrderByDecending is not null)
            {
                query = query.OrderByDescending(specification.OrderByDecending);
            }

            if (specification.Includes is not null && specification.Includes.Count>0)
            {
                foreach (var Exp in query )
                {
                    query=specification.Includes.Aggregate(query, (CurrentQuery, Expression) => CurrentQuery.Include(Expression));
                }
            }
            if (specification.IsPaggingEnabled)
            {
                query=query.Skip(specification.Skip).Take(specification.Take);
            }
            return query;
        }
    }
}
