/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同产品的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200513
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　类    名：ContractProudctsDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同产品的实体映射
    /// </summary>
    public class ContractProudctsDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 合同ID
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 产品名
        /// </summary>
        public string ProductName { get; set; } = string.Empty;
    }
}
