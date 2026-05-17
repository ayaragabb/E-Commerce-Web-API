using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared
{
    public class PagaintionResult<T>
    {
        public PagaintionResult(int pageSize, int pageIndex, int count, IEnumerable<T> data)
        {
            PageSize = pageSize;
            PageIndex = pageIndex;
            this.count = count;
            Data = data;
        }

        public int PageSize { get; set; }

        public int PageIndex { get; set; }

        public int count { get; set; }

        public IEnumerable<T> Data { get; set; }
    }
}
