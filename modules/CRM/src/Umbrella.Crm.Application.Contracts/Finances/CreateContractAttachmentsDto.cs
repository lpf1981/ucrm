/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建合同附件的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200513
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：CreateContractAttachmentsDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 创建合同附件的实体映射
    /// </summary>
    public class CreateContractAttachmentsDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 合同ID
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// 附件名
        /// </summary>
        public string AttachmentName { get; set; } = string.Empty;

        /// <summary>
        /// 附件类型
        /// </summary>
        public string AttachmentType { get; set; } = string.Empty;

        /// <summary>
        /// 附件尺寸
        /// </summary>
        public int AttachmentSize { get; set; }

        /// <summary>
        /// 文件地址
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; } = string.Empty;

    }
}
