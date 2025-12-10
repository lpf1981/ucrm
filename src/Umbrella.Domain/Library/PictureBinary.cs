/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：图片存储信息的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：PictureBinary
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Library
{
    /// <summary>
    /// PictureBinary:图片存储信息的实体类.
    /// </summary>
    [Serializable]
    [Table("S_L_PictureBinary")]
    public class PictureBinary : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public PictureBinary()
        {
        }
        [JsonConstructor]
        public PictureBinary(Guid id)
        {
            Id = id;
        }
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
