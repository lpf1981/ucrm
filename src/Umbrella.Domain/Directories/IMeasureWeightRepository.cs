/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量权重的接口类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200709
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Shop.Partners
* │　类    名：IMeasureDimensionRepository
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    /// <summary>
    /// 度量权重的接口类
    /// </summary>
    public interface IMeasureWeightRepository : IRepository<MeasureWeight, Guid>
    {
        /// <summary>
        /// 按系统关键字获取度量权重
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>度量权重</returns>
        Task<MeasureWeight> GetMeasureWeightBySystemKeyword(string systemKeyword);

        /// <summary>
        /// 获取所有度量权重
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="fromRatio">开始比率</param>
        /// <param name="toRatio">结束比率</param>
        /// <param name="skipCount">跳过的数据</param>
        /// <param name="maxResultCount">获取的数据大小</param>
        /// <param name="cancellationToken">取消异步令牌</param>
        /// <returns>度量权重</returns>
        Task<UmbrellaPagedResult<MeasureWeight>> GetPagedListAsync(string keyword, int? fromRatio, int? toRatio, int skipCount, int maxResultCount, string sorting = "", bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 转换权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertWeight(
            Guid baseDimensionId,
            int value,
            MeasureWeight sourceMeasureWeight,
            MeasureWeight targetMeasureWeight,
            bool round = true);

        /// <summary>
        /// 转换为主要度量权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertToPrimaryMeasureWeight(Guid baseDimensionId, int value, MeasureWeight sourceMeasureWeight);

        /// <summary>
        /// 从主权重转换
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertFromPrimaryMeasureWeight(
            Guid baseDimensionId,
            int value,
            MeasureWeight targetMeasureWeight);

    }
}
