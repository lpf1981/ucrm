/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：图片二进制流的映射实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200513
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：PictureBinaryDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 图片二进制流的映射实体类
    /// </summary>
    public class PictureBinaryDto : AuditedEntityDto<Guid>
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
