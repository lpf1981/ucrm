/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量维度的实体映射.
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20201221
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Shop.Products
* │　类    名：MeasureDimensionDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class MeasureDimensionDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 获取或设置名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置系统关键字
        /// </summary>
        public string SystemKeyword { get; set; }

        /// <summary>
        ///获取或设置比率
        /// </summary>
        public int Ratio { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
