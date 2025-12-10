using System;

namespace Umbrella.Crm.Models.Sales
{
    public class SearchContactModel
    {
        public Guid? CustomerId { get; set; }

        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;
    }
}
