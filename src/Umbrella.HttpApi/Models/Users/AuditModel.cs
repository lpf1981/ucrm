using System;

namespace Umbrella.Models.Users
{
    [Serializable]
    public class AuditModel
    {
        public Guid Id { get; set; }
        public string AuditNote { get; set; }
        public int State { get; set; }
    }
}
