/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同的分页实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：PagedContractDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同的分页实体
    /// </summary>
    public class PagedContractDto : PagedResultRequestDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; } = string.Empty;

        /// <summary>
        /// 合同编号
        /// </summary>
        public string ContractNumber { get; set; } = string.Empty;

        /// <summary>
        /// 最小金额
        /// </summary>
        public int? MinAmount { get; set; }

        /// <summary>
        /// 最大金额
        /// </summary>
        public int? MaxAmount { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// 业务机会
        /// </summary>
        public Guid? BusinessId { get; set; }

        /// <summary>
        /// 客户名
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 合同类型
        /// </summary>
        public int? ContractType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? State { get; set; }
    }
}
