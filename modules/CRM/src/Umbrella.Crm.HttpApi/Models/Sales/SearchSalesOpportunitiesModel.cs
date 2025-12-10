using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Sales
{
    public class SearchSalesOpportunitiesModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public DateTime[]? CreateTime { get; set; }

        public Guid? AssignorId { get; set; }
        public string? Name { get; set; }
    }
}
