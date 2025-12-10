using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Crm.Sales;

namespace Umbrella.Crm.Models.Finances
{
    public class ContractPageByCustomerModel
    {
        public Guid? CustomerId { get; set; }

        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public string? ContractNo { get; set; }

        public string? Keyword { get; set; }
    }
}
