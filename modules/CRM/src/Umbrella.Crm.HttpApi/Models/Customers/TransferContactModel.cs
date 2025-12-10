using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;

namespace Umbrella.Crm.Models.Customers
{
    public class TransferContactModel
    {
        public ContactTransferDto Contacts { get; set; }

        public Guid UserId { get; set; }
    }
}
