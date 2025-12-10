using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Users
{
    public class SharedBusinessCardModel
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public DateTime ViewDateTime { get; set; }
        /// <summary>
        /// 名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }
    }
}
