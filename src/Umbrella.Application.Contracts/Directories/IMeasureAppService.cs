using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    /// <summary>
    /// 维度接口
    /// </summary>
    public interface IMeasureAppService : IApplicationService
    {
        /// <summary>
        /// 删除度量维度
        /// </summary>
        /// <param name="measureDimension">度量维度ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteMeasureDimension(Guid measureDimension);

        /// <summary>
        /// 根据ID获取度量值
        /// </summary>
        /// <param name="measureDimensionId">度量维度ID</param>
        /// <returns>度量维度</returns>
        Task<MeasureDimensionDto> GetMeasureDimensionById(Guid measureDimensionId);

        /// <summary>
        /// 按系统关键字获取度量维度
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>测量尺寸</returns>
        Task<MeasureDimensionDto> GetMeasureDimensionBySystemKeyword(string systemKeyword);

        /// <summary>
        /// 获取所有度量维度
        /// </summary>
        /// <returns>测量尺寸</returns>
        Task<PagedResultDto<MeasureDimensionDto>> GetPagedListAsync(PagedMeasureDimensionDto input);

        /// <summary>
        /// 插入测量维度
        /// </summary>
        /// <param name="measure">测量尺寸</param>
        /// <returns>插入的数据ID</returns>
        Task<Guid> InsertMeasureDimension(CreateMeasureDimensionDto measure);

        /// <summary>
        /// 更新度量标注
        /// </summary>
        /// <param name="measure">度量维度</param>
        /// <returns>无返回值</returns>
        Task<bool> UpdateMeasureDimension(MeasureDimensionDto measure);

        /// <summary>
        /// 拷贝度量信息
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>换算值</returns>
        Task<int> ConvertDimension(
            int value,
            MeasureDimensionDto sourceMeasureDimension,
            MeasureDimensionDto targetMeasureDimension,
            bool round = true);

        /// <summary>
        /// 转换为主要度量维度
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <returns>换算值</returns>
        Task<int> ConvertToPrimaryMeasureDimension(
            int value,
            MeasureDimensionDto sourceMeasureDimension);

        /// <summary>
        /// 从主维度转换
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <returns>换算值</returns>
        Task<int> ConvertFromPrimaryMeasureDimension(
            int value,
            MeasureDimensionDto targetMeasureDimension);

        /// <summary>
        /// 删除度量权重
        /// </summary>
        /// <param name="measureWeight">度量权重</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteMeasureWeight(Guid measureWeight);

        /// <summary>
        /// 按标识符获取度量权重
        /// </summary>
        /// <param name="measureWeightId">权重ID</param>
        /// <returns>度量权重</returns>
        Task<MeasureWeightDto> GetMeasureWeightById(Guid measureWeightId);

        /// <summary>
        /// 按系统关键字获取度量权重
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>度量权重</returns>
        Task<MeasureWeightDto> GetMeasureWeightBySystemKeyword(string systemKeyword);

        /// <summary>
        /// 获取所有度量权重
        /// </summary>
        /// <returns>度量权重</returns>
        Task<PagedResultDto<MeasureWeightDto>> GetAllMeasureWeights(PagedMeasureWeightDto input);

        /// <summary>
        /// 插入度量权重
        /// </summary>
        /// <param name="measure">度量权重</param>
        /// <returns>返回插入的数据ID</returns>
        Task<Guid> InsertMeasureWeight(CreateMeasureWeightDto measure);

        /// <summary>
        /// 更新度量权重
        /// </summary>
        /// <param name="measure">度量权重</param>
        /// <returns>无返回值</returns>
        Task<bool> UpdateMeasureWeight(MeasureWeightDto measure);

        /// <summary>
        /// 转换权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertWeight(
            int value,
            MeasureWeightDto sourceMeasureWeight,
            MeasureWeightDto targetMeasureWeight,
            bool round = true);

        /// <summary>
        /// 转换为主要度量权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertToPrimaryMeasureWeight(int value, MeasureWeightDto sourceMeasureWeight);

        /// <summary>
        /// 从主权重转换
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <returns>转换后的值</returns>
        Task<int> ConvertFromPrimaryMeasureWeight(
            int value,
            MeasureWeightDto targetMeasureWeight);
    }
}
