using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedUserDto : PagedResultRequestDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string? Filter { get; set; }

        public Guid VendorId { get; set; }
    }
}
