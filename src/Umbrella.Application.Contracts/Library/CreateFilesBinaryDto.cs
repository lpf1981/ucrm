/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：创建文件存储信息的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：CreateFilesBinaryDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 创建图片存储信息的实体映射
    /// </summary>
    public class CreateFilesBinaryDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 二进制流
        /// </summary>
        public byte[] BinaryData { get; set; }

        /// <summary>
        /// 图片ID
        /// </summary>
        public Guid PictureId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
