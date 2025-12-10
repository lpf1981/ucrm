using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Cache
{
    public class RedisInstanceOptions
    {
        public string Host { get; set; }
        public string Port { get; set; }
        public string Password { get; set; }
        public int Database { get; set; }
    }
}
