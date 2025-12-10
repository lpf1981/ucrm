/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：电话薄（联系人）的分页实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200422
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedContactsInfosDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 电话薄（联系人）的分页实体
    /// </summary>
    public class PagedContactsInfoDto : PagedResultRequestDto
    {
        public string? Keyword { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; } = string.Empty;

        public Guid? CustomerId { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? QQ { get; set; }
        public string? WeChat { get; set; }
    }
}
