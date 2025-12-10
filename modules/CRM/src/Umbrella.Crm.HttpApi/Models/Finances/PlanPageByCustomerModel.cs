using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Finances
{
    public class PlanPageByCustomerModel
    {
        public Guid CustomerId { get; set; }
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;
    }
}
