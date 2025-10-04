using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.DTOs
{
    public class PaginatedOrderDTO
    {
        public IEnumerable<OrderDTO> Items { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
