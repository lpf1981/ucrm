/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：图片实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library.Domain
* │　类    名：Picture
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Library
{
    /// <summary>
    /// Picture:图片实体类.
    /// </summary>
    [Serializable]
    [Table("S_L_Picture")]
    public class Picture : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Picture(){}
        public Picture(Guid id) : base(id)
        {
        }
        /// <summary>
        /// 图片mime类型
        /// </summary>
        [StringLength(256)]
        public string MimeType { get; set; }

        /// <summary>
        /// 图片保存的名字
        /// </summary>
        [StringLength(256)]
        public string OriginalName { get; set; }

        /// <summary>
        /// 图片的SEO友好文件名
        /// </summary>
        [StringLength(256)]
        public string SeoFilename { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“alt”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        [StringLength(2000)]
        public string? AltAttribute { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“title”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        [StringLength(256)]
        public string? TitleAttribute { get; set; }

        /// <summary>
        /// 图片尺寸
        /// </summary>
        public int PictureSize { get; set; }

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
        [StringLength(256)]
        public string VirtualPath { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
