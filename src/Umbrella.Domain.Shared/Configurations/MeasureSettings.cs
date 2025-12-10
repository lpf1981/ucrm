/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量设置
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20210301
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Shop.Configurations
* │　类    名：MeasureSettings
* └──────────────────────────────────────────────────────────────┘
*/
using System;

namespace Umbrella.Configurations
{
    /// <summary>
    /// 度量设置
    /// </summary>
    public class MeasureSettings
    {
        /// <summary>
        /// 基准尺寸标识符
        /// </summary>
        public Guid BaseDimensionId { get; set; }

        /// <summary>
        /// 基本重量标识符
        /// </summary>
        public Guid BaseWeightId { get; set; }
    }
}
