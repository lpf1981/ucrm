using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Finances
{
    public class ReceiptsRecordPageModel
    {
        public string? Keyword { get; set; }

        public Guid? CustomerId { get; set; }

        public Guid? ContractId { get; set; }

        public int? State { get; set; }

        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;
    }
}
