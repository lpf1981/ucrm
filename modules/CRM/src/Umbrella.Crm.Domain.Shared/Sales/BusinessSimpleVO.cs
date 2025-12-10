using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Sales
{
    public class BusinessSimpleVO
    {
        public Guid Id { get; set; }

        public Guid? CustomerId { get; set; }

        public string Name { get; set; }
    }
}
