using Domain.Model.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepoInterface
{
    public interface Specification<TEntity,Tkey> where TEntity : BaseEntity<Tkey>
    {
        public Expression<Func<TEntity, bool>>? Creteria { get; }
        public List<Expression<Func<TEntity,object>>> Includes { get; }
        public Expression<Func<TEntity,object>> OrderBy { get; }
        public Expression<Func<TEntity, object>> OrderByDecending { get; }
        public int Take { get; }
        public int Skip { get; }
        public bool IsPaggingEnabled { get; set; }
    }
}
