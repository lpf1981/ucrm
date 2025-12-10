/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：客户的分页实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedCustomerInfoDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户的分页实体类
    /// </summary>
    public class PagedCustomerInfoDto : PagedResultRequestDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; } = string.Empty;
        public int? SceneType { get; set; }
        public int? IndustryId { get; set; }
        public int? Level { get; set; }
        public int? Source { get; set; }
        public List<Guid>? Ids { get; set; }
        /// <summary>
        /// 电话号码
        /// </summary>
        public string Mobile { get; set; } = string.Empty;

        public Guid? UserId { get; set; }
        public Guid? CustomerId { get; set; }
        /// <summary>
        /// 最低信用评级
        /// </summary>
        public int? MinCreditRating { get; set; }

        /// <summary>
        /// 最高信用评级
        /// </summary>
        public int? MaxCreditRating { get; set; }
    }
}
