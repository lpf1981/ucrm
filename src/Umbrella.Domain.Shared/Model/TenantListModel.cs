using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Umbrella
{
    public class TenantListModel
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; }
        public string ContactName { get; set; }
        public string ContactMobile { get; set; }
        public int? Status { get; set; }
        public string Domain { get; set; }
        public Guid? PackageId { get; set; }
        public string PackageName { get; set; }
        public string Username { get; set; }
        public DateTime? ExpireTime { get; set; }
        public int AccountCount { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
