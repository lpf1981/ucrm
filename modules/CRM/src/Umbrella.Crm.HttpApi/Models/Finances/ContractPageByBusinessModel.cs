using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Finances
{
    public class ContractPageByBusinessModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public string? ContractNo { get; set; }

        public string? Keyword { get; set; }

        public Guid? BusinessId { get; set; }
    }
}
