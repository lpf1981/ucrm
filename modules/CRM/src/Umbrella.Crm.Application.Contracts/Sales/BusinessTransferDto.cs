using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Sales
{
    public class BusinessTransferDto
    {
        public Guid Id { get; set; }

        public Guid NewOwnerUserId { get; set; }

        public int OldLevel { get; set; }
    }
}
