using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Users
{
    public class LockUserDto
    {
        public Guid UserId { get; set; }

        public bool Locked { get; set; }
    }
}
