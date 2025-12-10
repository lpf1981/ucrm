using System;

namespace Umbrella.Crm.Sales
{
    public class OpportunitiesTransferDto
    {
        public Guid Id { get; set; }

        public Guid NewOwnerUserId { get; set; }
    }
}
