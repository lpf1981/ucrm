using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    public class CreateCountryRegionDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 获取或设置名称
        /// </summary>
        [StringLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否允许向该国家/地区计费
        /// </summary>
        public bool AllowsBilling { get; set; }

        /// <summary>
        /// 父节点
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 父节点,用‘/’分割，最后一个是自己的guid
        /// </summary>
        public string? ParentNotes { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否允许运送到此国家/地区
        /// </summary>
        public bool AllowsShipping { get; set; }

        /// <summary>
        /// 获取或设置两个字母的ISO代码
        /// </summary>
        [StringLength(64)]
        public string TwoLetterIsoCode { get; set; }

        /// <summary>
        /// 获取或设置三个字母的ISO代码
        /// </summary>
        [StringLength(64)]
        public string ThreeLetterIsoCode { get; set; }

        /// <summary>
        /// 缩写
        /// </summary>
        [StringLength(32)]
        public string Abbreviation { get; set; }
        /// <summary>
        /// 获取或设置数字ISO代码
        /// </summary>
        public int NumericIsoCode { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否必须向该国家/地区的客户收取增值税
        /// </summary>
        public bool SubjectToVat { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示实体是否已发布
        /// </summary>
        public bool Published { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

    }
}
