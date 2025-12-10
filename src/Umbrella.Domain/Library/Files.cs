using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Library
{
    /// <summary>
    /// Files:文件实体类.
    /// </summary>
    [Serializable]
    [Table("S_L_Files")]
    public class Files : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Files()
        {
        }
        [JsonConstructor]
        public Files(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 文件mime类型
        /// </summary>
        [StringLength(256)]
        public string MimeType { get; set; }

        /// <summary>
        ///文件存的名字
        /// </summary>
        [StringLength(256)]
        public string OriginalName { get; set; }

        /// <summary>
        /// 文件的SEO友好文件名
        /// </summary>
        [StringLength(256)]
        public string SeoFilename { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“alt”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        [StringLength(2000)]
        public string AltAttribute { get; set; }

        /// <summary>
        /// 获取或设置“img”元素的“title”属性。如果为空，则使用默认规则（例如产品名称）
        /// </summary>
        [StringLength(256)]
        public string TitleAttribute { get; set; }

        /// <summary>
        /// 图片尺寸
        /// </summary>
        public int FileSize { get; set; }

        /// <summary>
        /// 指示文件是否为新文件
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// 存储在数据库还是服务器
        /// </summary>
        public bool StoreInDb { get; set; }

        /// <summary>
        /// 获取或设置文件虚拟路径
        /// </summary>
        [StringLength(256)]
        public string VirtualPath { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
