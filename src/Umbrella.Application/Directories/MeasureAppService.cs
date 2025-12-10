/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量维度服务
* │　作    者：David.Liu
* │
* │　版    本：0.01
* │　创建时间：chingcy - 20201226
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Shop.Products
* │　类    名：MeasureService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Configurations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    /// <summary>
    /// 度量维度服务
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public partial class MeasureAppService : ApplicationService, IMeasureAppService
    {
        #region Fields

        private readonly IMeasureDimensionRepository _measureDimensionRepository; // 度量维度的数据仓库
        private readonly IMeasureWeightRepository _measureWeightRepository; // 度量权重的数据仓库
        private readonly MeasureSettings _measureSettings; // 度量设置

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="measureDimensionRepository">度量维度的数据仓库</param>
        /// <param name="measureWeightRepository">度量权重的数据仓库</param>
        /// <param name="commonSettingService">度量设置</param>
        public MeasureAppService(
            IMeasureDimensionRepository measureDimensionRepository,
            IMeasureWeightRepository measureWeightRepository)
        {
            _measureDimensionRepository = measureDimensionRepository;
            _measureWeightRepository = measureWeightRepository;
        }

        #endregion

        #region Methods

        #region Dimensions

        #region 删除度量维度

        /// <summary>
        /// 删除度量维度
        /// </summary>
        /// <param name="measureDimension">度量维度ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteMeasureDimension(Guid measureDimension)
        {
            if (measureDimension == Guid.Empty)
            {
                return false;
            }

            await _measureDimensionRepository.DeleteAsync(measureDimension);

            return true;
        }
        #endregion

        #region 根据ID获取度量值

        /// <summary>
        /// 根据ID获取度量值
        /// </summary>
        /// <param name="measureDimensionId">度量维度ID</param>
        /// <returns>度量维度</returns>
        public async Task<MeasureDimensionDto> GetMeasureDimensionById(Guid measureDimensionId)
        {
            if (measureDimensionId == Guid.Empty)
            {
                return null;
            }

            var result = await _measureDimensionRepository.GetAsync(measureDimensionId);

            return ObjectMapper.Map<MeasureDimension, MeasureDimensionDto>(result);
        }
        #endregion

        #region 按系统关键字获取度量维度

        /// <summary>
        /// 按系统关键字获取度量维度
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>测量尺寸</returns>
        public async Task<MeasureDimensionDto> GetMeasureDimensionBySystemKeyword(string systemKeyword)
        {
            if (string.IsNullOrEmpty(systemKeyword))
            {
                return null;
            }

            var result = await _measureDimensionRepository.GetMeasureDimensionBySystemKeyword(systemKeyword);

            return ObjectMapper.Map<MeasureDimension, MeasureDimensionDto>(result);
        }
        #endregion

        #region 获取所有度量维度

        /// <summary>
        /// 获取所有度量维度
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>测量尺寸</returns>
        public async Task<PagedResultDto<MeasureDimensionDto>> GetPagedListAsync(PagedMeasureDimensionDto input)
        {
            var result = await _measureDimensionRepository.GetPagedListAsync(input.Keyword, input.FromRatio, input.ToRatio, input.SkipCount, input.MaxResultCount);
            var list = ObjectMapper.Map<List<MeasureDimension>, List<MeasureDimensionDto>>(result.Items);

            return new PagedResultDto<MeasureDimensionDto>(result.TotalCount, list);
        }
        #endregion

        #region 插入测量维度

        /// <summary>
        /// 插入测量维度
        /// </summary>
        /// <param name="measure">测量尺寸</param>
        /// <returns>插入的数据ID</returns>
        public async Task<Guid> InsertMeasureDimension(CreateMeasureDimensionDto measure)
        {
            if (measure == null)
            {
                return Guid.Empty;
            }

            var model = ObjectMapper.Map<CreateMeasureDimensionDto, MeasureDimension>(measure);
            var result = await _measureDimensionRepository.InsertAsync(model);
            return result.Id;
        }
        #endregion

        #region 更新度量标

        /// <summary>
        /// 更新度量标注
        /// </summary>
        /// <param name="measure">度量维度</param>
        /// <returns>无返回值</returns>
        public async Task<bool> UpdateMeasureDimension(MeasureDimensionDto measure)
        {
            if (measure == null)
            {
                return false;
            }

            var model = ObjectMapper.Map<MeasureDimensionDto, MeasureDimension>(measure);
            await _measureDimensionRepository.UpdateAsync(model);
            return true;
        }
        #endregion

        #region 拷贝度量信息

        /// <summary>
        /// 拷贝度量信息
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertDimension(
            int value,
            MeasureDimensionDto sourceMeasureDimension,
            MeasureDimensionDto targetMeasureDimension,
            bool round = true)
        {
            var source = ObjectMapper.Map<MeasureDimensionDto, MeasureDimension>(sourceMeasureDimension);
            var target = ObjectMapper.Map<MeasureDimensionDto, MeasureDimension>(targetMeasureDimension);
            return await _measureDimensionRepository.ConvertDimension(_measureSettings.BaseDimensionId, value, source, target, round);
        }
        #endregion

        #region 转换为主要度量维度

        /// <summary>
        /// 转换为主要度量维度
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertToPrimaryMeasureDimension(
            int value,
            MeasureDimensionDto sourceMeasureDimension)
        {
            var source = ObjectMapper.Map<MeasureDimensionDto, MeasureDimension>(sourceMeasureDimension);
            return await _measureDimensionRepository.ConvertToPrimaryMeasureDimension(_measureSettings.BaseDimensionId, value, source);
        }
        #endregion

        #region 从主维度转换

        /// <summary>
        /// 从主维度转换
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertFromPrimaryMeasureDimension(
            int value,
            MeasureDimensionDto targetMeasureDimension)
        {
            var target = ObjectMapper.Map<MeasureDimensionDto, MeasureDimension>(targetMeasureDimension);
            return await _measureDimensionRepository.ConvertFromPrimaryMeasureDimension(_measureSettings.BaseDimensionId, value, target);
        }
        #endregion

        #endregion

        #region Weights

        #region 删除度量权重

        /// <summary>
        /// 删除度量权重
        /// </summary>
        /// <param name="measureWeight">度量权重</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteMeasureWeight(Guid measureWeight)
        {
            if (measureWeight == Guid.Empty)
            {
                return false;
            }

            await _measureWeightRepository.DeleteAsync(measureWeight);
            return false;
        }
        #endregion

        #region 按标识符获取度量权重

        /// <summary>
        /// 按标识符获取度量权重
        /// </summary>
        /// <param name="measureWeightId">权重ID</param>
        /// <returns>度量权重</returns>
        public async Task<MeasureWeightDto> GetMeasureWeightById(Guid measureWeightId)
        {
            if (measureWeightId == Guid.Empty)
            {
                return null;
            }

            var result = await _measureWeightRepository.GetAsync(measureWeightId);

            return ObjectMapper.Map<MeasureWeight, MeasureWeightDto>(result);
        }
        #endregion

        #region 按系统关键字获取度量权重

        /// <summary>
        /// 按系统关键字获取度量权重
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>度量权重</returns>
        public async Task<MeasureWeightDto> GetMeasureWeightBySystemKeyword(string systemKeyword)
        {
            var result = await _measureWeightRepository.GetMeasureWeightBySystemKeyword(systemKeyword);

            return ObjectMapper.Map<MeasureWeight, MeasureWeightDto>(result);
        }
        #endregion

        #region 获取所有度量权重

        /// <summary>
        /// 获取所有度量权重
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>度量权重</returns>
        public async Task<PagedResultDto<MeasureWeightDto>> GetAllMeasureWeights(PagedMeasureWeightDto input)
        {
            var result = await _measureWeightRepository.GetPagedListAsync(input.Keyword, input.FromRatio, input.ToRatio, input.SkipCount, input.MaxResultCount);
            var list = ObjectMapper.Map<List<MeasureWeight>, List<MeasureWeightDto>>(result.Items);

            return new PagedResultDto<MeasureWeightDto>(result.TotalCount, list);
        }
        #endregion

        #region 插入度量权重

        /// <summary>
        /// 插入度量权重
        /// </summary>
        /// <param name="measure">度量权重</param>
        /// <returns>返回插入的数据ID</returns>
        public async Task<Guid> InsertMeasureWeight(CreateMeasureWeightDto measure)
        {
            if (measure == null)
            {
                return Guid.Empty;
            }

            var model = ObjectMapper.Map<CreateMeasureWeightDto, MeasureWeight>(measure);

            var result = await _measureWeightRepository.InsertAsync(model);
            return result.Id;
        }
        #endregion

        #region 更新度量权重

        /// <summary>
        /// 更新度量权重
        /// </summary>
        /// <param name="measure">度量权重</param>
        /// <returns>无返回值</returns>
        public async Task<bool> UpdateMeasureWeight(MeasureWeightDto measure)
        {
            if (measure == null || measure.Id == Guid.Empty)
            {
                return false;
            }

            var model = ObjectMapper.Map<MeasureWeightDto, MeasureWeight>(measure);
            var result = await _measureWeightRepository.UpdateAsync(model);
            return result.Id == measure.Id;
        }
        #endregion

        #region 转换权重

        /// <summary>
        /// 转换权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertWeight(
            int value,
            MeasureWeightDto sourceMeasureWeight,
            MeasureWeightDto targetMeasureWeight,
            bool round = true)
        {
            var source = ObjectMapper.Map<MeasureWeightDto, MeasureWeight>(sourceMeasureWeight);
            var target = ObjectMapper.Map<MeasureWeightDto, MeasureWeight>(targetMeasureWeight);
            return await _measureWeightRepository.ConvertWeight(_measureSettings.BaseWeightId, value, source, target, round);
        }
        #endregion

        #region 转换为主要度量权重

        /// <summary>
        /// 转换为主要度量权重
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertToPrimaryMeasureWeight(int value, MeasureWeightDto sourceMeasureWeight)
        {
            var source = ObjectMapper.Map<MeasureWeightDto, MeasureWeight>(sourceMeasureWeight);
            return await _measureWeightRepository.ConvertToPrimaryMeasureWeight(_measureSettings.BaseWeightId, value, source);
        }
        #endregion

        #region 从主权重转换

        /// <summary>
        /// 从主权重转换
        /// </summary>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertFromPrimaryMeasureWeight(
            int value,
            MeasureWeightDto targetMeasureWeight)
        {
            var target = ObjectMapper.Map<MeasureWeightDto, MeasureWeight>(targetMeasureWeight);
            return await _measureWeightRepository.ConvertFromPrimaryMeasureWeight(_measureSettings.BaseWeightId, value, target);
        }
        #endregion

        #endregion

        #endregion
    }
}