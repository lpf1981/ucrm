using System;

namespace Umbrella.Models.Users.App
{
    public class AppSearchServiceMessageModel : SearchRequestBase
    {
        public Guid UserId { get; set; }
    }
}
