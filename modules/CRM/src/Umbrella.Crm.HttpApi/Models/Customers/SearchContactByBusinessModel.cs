using System;

namespace Umbrella.Crm.Models.Customers
{
    public class SearchContactByBusinessModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public Guid BusinessId { get; set; }
    }
}
