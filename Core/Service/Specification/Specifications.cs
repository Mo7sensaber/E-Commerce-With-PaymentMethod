using Domain.Model.Products;
using Domain.RepoInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
    abstract class Specifications<TEntity, Tkey> : Specification<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        protected Specifications(Expression<Func<TEntity,bool>>? CreteriaExpression)
        {
            Creteria = CreteriaExpression;

        }
        public Expression<Func<TEntity, bool>>? Creteria { get; private set; }

        public List<Expression<Func<TEntity, object>>> Includes { get; } = [];

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression) =>
             Includes.Add(includeExpression);

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public Expression<Func<TEntity, object>> OrderByDecending { get; private set; }


        protected void AddOrderBy(Expression<Func<TEntity,object>> orderExp)
        {
            OrderBy = orderExp;
        }

        protected void AddOrderByDecending(Expression<Func<TEntity,object>> orderDecExp)
        {
            OrderByDecending = orderDecExp;
        }

        public int Take { get; private set; }

        public int Skip { get; private set; }
        public bool IsPaggingEnabled { get; set; } = false;
        protected void ApplyPagging(int pageNumber, int pageSize)
        {
            IsPaggingEnabled = true;
            Skip = (pageNumber - 1) * pageSize;
            Take = pageSize;
        }

    }
}
