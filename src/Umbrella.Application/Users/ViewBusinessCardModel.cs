using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Users
{
    public class ViewBusinessCardModel
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public DateTime ViewDateTime { get; set; }
        /// <summary>
        /// 名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 通过分享记录进来查看
        /// </summary>
        public Guid? SharedId { get; set; }
    }
}
