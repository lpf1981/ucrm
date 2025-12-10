/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：电话薄分页查询参数
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedPhoneBookDto
* └──────────────────────────────────────────────────────────────┘
*/
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// CreatePhoneBookDto:创建电话簿的映射类.
    /// modify: David.Liu/2020.4.14
    /// mark:修改了状态类型
    /// </summary>
    public class PagedPhoneBookDto : PagedResultRequestDto
    {
        /// <summary>
        /// 状态
        /// </summary>
        public int? State { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string? Keyword { get; set; }

        public string? PhoneNumber { get; set;}
    }
}
