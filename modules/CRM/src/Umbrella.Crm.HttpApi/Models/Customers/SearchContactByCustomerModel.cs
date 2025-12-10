using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Customers
{
    public class SearchContactByCustomerModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public Guid CustomerId { get; set; }
    }
}
