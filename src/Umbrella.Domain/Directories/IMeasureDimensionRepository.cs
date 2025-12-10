/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量维度的接口类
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
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    /// <summary>
    /// 度量维度的接口类
    /// </summary>
    public interface IMeasureDimensionRepository : IRepository<MeasureDimension, Guid>
    {
        /// <summary>
        /// 按系统关键字获取度量维度
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>测量尺寸</returns>
        Task<MeasureDimension> GetMeasureDimensionBySystemKeyword(string systemKeyword);

        /// <summary>
        /// 获取所有度量维度
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="fromRatio">开始比率</param>
        /// <param name="toRatio">结束比率</param>
        /// <param name="skipCount">跳过的数据</param>
        /// <param name="maxResultCount">获取的数据大小</param>
        /// <param name="cancellationToken">取消异步令牌</param>
        /// <returns>测量尺寸</returns>
        Task<UmbrellaPagedResult<MeasureDimension>> GetPagedListAsync(string keyword, int? fromRatio, int? toRatio, int skipCount, int maxResultCount, string sorting = "", CancellationToken cancellationToken = default);

        /// <summary>
        /// 拷贝度量信息
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>换算值</returns>
        Task<int> ConvertDimension(
            Guid baseDimensionId,
            int value,
            MeasureDimension sourceMeasureDimension,
            MeasureDimension targetMeasureDimension,
            bool round = true);

        /// <summary>
        /// 转换为主要度量维度
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <returns>换算值</returns>
        Task<int> ConvertToPrimaryMeasureDimension(
            Guid baseDimensionId,
            int value,
            MeasureDimension sourceMeasureDimension);

        /// <summary>
        /// 从主维度转换
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <returns>换算值</returns>
        Task<int> ConvertFromPrimaryMeasureDimension(
            Guid baseDimensionId,
            int value,
            MeasureDimension targetMeasureDimension);
    }
}
