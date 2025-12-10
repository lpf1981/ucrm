/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建货币信息的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200720
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Umbrella.Directories
* │　类    名：CreateCurrencyDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 创建货币信息的实体映射
    /// </summary>
    public class CreateCurrencyDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 货币名
        /// </summary>
        [MaxLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 货币编号
        /// </summary>
        [MaxLength(128)]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// 汇率
        /// </summary>
        public int Rate { get; set; }

        /// <summary>
        /// 获取或设置显示区域设置
        /// </summary>
        [MaxLength(64)]
        public string DisplayLocale { get; set; }

        /// <summary>
        /// 获取或设置自定义格式
        /// </summary>
        [MaxLength(256)]
        public string CustomFormatting { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示实体是否限制/限制到某些店铺中
        /// </summary>
        public bool LimitedToStores { get; set; }

        /// <summary>
        /// 是否发布
        /// </summary>
        public bool Published { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 获取或设置舍入类型标识符
        /// </summary>
        public int RoundingTypeId { get; set; }
    }
}
