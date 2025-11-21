using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared
{
    public class ProductQueryParams
    {
        public int? brandId { get; set; }
        public int? typeId { get; set; }
        public string? search { get; set; }
        public ProductSortingOptions Sort { get; set; }

        private int _pageIndex = 1;
        public int PageIndex
        {
            get
            {
                return _pageIndex;
            }
            set
            {
                _pageIndex = (value <= 0) ? 1 : value;
            }
        }
        private const int DeafultPageSize = 5;
        private const int MaxPageSize = 10;
        private int _pageSize = DeafultPageSize;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                if(value <= 0)
                    _pageSize = DeafultPageSize;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;
            }
        }
    }
}
