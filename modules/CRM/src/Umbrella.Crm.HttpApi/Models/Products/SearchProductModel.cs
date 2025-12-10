using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Products
{
    public class SearchProductModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public string? Name { get; set; }
        public int? Status { get; set; }
    }
}
