using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class Pagination<TEntity>
    {
        public Pagination(int pageIndex, int pageSize, int totalCount, IEnumerable<TEntity> data)
        {
            this.pageIndex = pageIndex;
            this.pageSize = pageSize;
            this.Count = totalCount;
            Data = data;
        }

        public int pageIndex {  get; set; }
        public int pageSize {  get; set; }
        public int Count {  get; set; }
        public IEnumerable<TEntity> Data { get; set; }
    }
}
