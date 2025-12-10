using System;
using Umbrella.Crm.Finances;

namespace Umbrella.Crm.Models.Finances
{
    public class ContractTransferVo
    {
        public ContractTransferDto Contract { get; set; }

        public Guid UserId { get; set; }
    }
}
