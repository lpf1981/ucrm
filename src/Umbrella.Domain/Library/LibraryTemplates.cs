/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：模板的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：Templates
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
    /// LibraryTemplates:模板实体类.
    /// </summary>
    [Serializable]
    [Table("S_L_LibraryTemplates")]
    public class LibraryTemplates : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public LibraryTemplates()
        {
        }
        [JsonConstructor]
        public LibraryTemplates(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 模板名
        /// </summary>
        [StringLength(256)]
        [Required]
        public string TempaleName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [StringLength(2000)]
        public string TempaleDescribe { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        [StringLength(4000)]
        public string TempaleDetails { get; set; }

        /// <summary>
        /// 是否使用了文件，true时，TempaleDetails保存的是地址
        /// </summary>
        public bool UseFile { get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        public int TemplateTypeId { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 获取或设置此模板不支持的以逗号分隔的类型标识符列表
        /// TempaleTypeId=10，对应产品ID， TempaleTypeId=20,对应栏目
        /// </summary>
        [StringLength(2000)]
        public string IgnoredTypes { get; set; }
    }
}
