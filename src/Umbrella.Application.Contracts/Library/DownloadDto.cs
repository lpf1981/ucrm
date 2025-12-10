/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：下载信息实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：DownloadDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 下载信息实体类
    /// </summary>
    public class DownloadDto : AuditedEntityDto<Guid>
    {

        /// <summary>
        /// 是否使用指定地址下载
        /// </summary>
        public bool UseDownloadUrl { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 下载二进制文件
        /// </summary>
        public byte[] DownloadBinary { get; set; }

        /// <summary>
        /// 下载的mime类型
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 下载的文件名
        /// </summary>
        public string Filename { get; set; }

        /// <summary>
        /// 扩展名
        /// </summary>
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
