using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class AppPagedServiceMessageRequest : PagedResultRequestDto
    {
        public Guid UserId { get; set; }
    }
}
