using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared
{
    public class ProductQueryParam
    {
        public int? brandId {get; set;}

        public int? typeId {get; set;}

        public string? search {get; set;}

        public ProductOrderOptions? sort {get; set;}

        private int _pageIndex = 1;

        public int PageIndex
        {
            get { return _pageIndex; }
            set 
            {
                _pageIndex =(value<=0)?0:value;
            }
        }
        private const int _defualtPageSize = 5;
        private const int _maxPageSize = 5;
        private int _pageSize = _defualtPageSize;

        public int Pagesize
        {
            get { return _pageSize; }
            set
            {
                if (value <= 0)
                {
                    _pageSize = _defualtPageSize;
                }
                else if(value>=10)
                {
                    _pageSize= _maxPageSize;
                }
                else
                {
                    _pageSize = value;
                }
            }
        }
    }
}
