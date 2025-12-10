using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Social
{
    public class PagedSocialUserDto : PagedResultRequestDto
    {
        public int? Type { get; set; }
        public string? Nickname { get; set; }
        public string? Openid { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
