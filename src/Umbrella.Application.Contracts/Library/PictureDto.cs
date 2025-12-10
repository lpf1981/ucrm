/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：图片信息的映射实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20210617
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：PictureDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 图片信息的映射实体类
    /// </summary>
    public class PictureDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 图片mime类型
        /// </summary>
        public string MimeType { get; set; }

        /// <summary>
        /// 图片的SEO友好文件名
        /// </summary>
        public string SeoFilename { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“alt”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        public string AltAttribute { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“title”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        public string TitleAttribute { get; set; }

        /// <summary>
        /// 指示图片是否为新图片
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// 存储在数据库还是服务器
        /// </summary>
        public bool StoreInDb { get; set; }

        /// <summary>
        /// 获取或设置图片虚拟路径
        /// </summary>
        public string VirtualPath { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
