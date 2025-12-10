/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建度量维度信息的实体映射
* │　作    者：David.Liu
* │
* │　版    本：0.01
* │　创建时间：chingcy - 20200720
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directories
* │　类    名：CreateMeasureDimensionDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    /// <summary>
    /// 创建度量维度信息的实体映射
    /// </summary>
    public class CreateMeasureDimensionDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 获取或设置名称
        /// </summary>
        [MaxLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置系统关键字
        /// </summary>
        [MaxLength(256)]
        public string SystemKeyword { get; set; }

        /// <summary>
        /// 获取或设置比率
        /// </summary>
        public int Ratio { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

    }
}
