/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：下载信息的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：Download
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Library
{
    /// <summary>
    /// Download:下载信息的实体类.
    /// </summary>
    [Serializable]
    [Table("S_L_Download")]
    public class Download : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Download()
        {
        }
        [JsonConstructor]
        public Download(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 是否使用指定地址下载
        /// </summary>
        public bool UseDownloadUrl { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        [StringLength(640)]
        [Required]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 下载二进制文件
        /// </summary>
        public byte[] DownloadBinary { get; set; }

        /// <summary>
        /// 下载的mime类型
        /// </summary>
        [StringLength(256)]
        public string ContentType { get; set; }

        /// <summary>
        /// 下载的文件名
        /// </summary>
        [StringLength(256)]
        public string Filename { get; set; }

        /// <summary>
        /// 扩展名
        /// </summary>
        [StringLength(64)]
        public string Extension { get; set; }

        /// <summary>
        /// 是否是新的下载
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
