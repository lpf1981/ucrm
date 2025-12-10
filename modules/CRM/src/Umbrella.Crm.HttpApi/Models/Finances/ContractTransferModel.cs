using System;
using Umbrella.Crm.Finances;

namespace Umbrella.Crm.Models.Finances
{
    public class ContractTransferModel
    {
        public ContractTransferDto Contract { get; set; }

        public Guid UserId { get; set; }
    }
}
