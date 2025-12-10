/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：开发计划的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: UCrm.Application.Sales
* │　类    名：DevelopmentPlanService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 开发计划的业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class DevelopmentPlanAppService : UmbrellaCrmAppService, IDevelopmentPlanAppService
    {
        #region Fields
        private readonly IDevelopmentPlanRepository _developmentPlanRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">开发技术</param>
        public DevelopmentPlanAppService(
            IDevelopmentPlanRepository developmentPlanRepository)
        {
            _developmentPlanRepository = developmentPlanRepository;
        }
        #endregion

        #region Methods

        #region 添加计划

        /// <summary>
        /// 添加计划
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateDevelopmentPlanDto input)
        {
            var entity = ObjectMapper.Map<CreateDevelopmentPlanDto, DevelopmentPlan>(input);
            entity.TenantId = CurrentTenant.Id;
            var result = await _developmentPlanRepository.InsertAsync(entity);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除计划

        /// <summary>
        /// 删除计划
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            await _developmentPlanRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns></returns>
        public async Task<DevelopmentPlanDto> GetAsync(Guid id)
        {
            var result = await _developmentPlanRepository.GetAsync(id);

            return ObjectMapper.Map<DevelopmentPlan, DevelopmentPlanDto>(result);
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<List<DevelopmentPlanDto>> GetListAsync(List<Guid> input)
        {
            var list = await _developmentPlanRepository.GetListAsync(c=> input.Contains(c.Id));
            return ObjectMapper.Map<List<DevelopmentPlan>, List<DevelopmentPlanDto>>(list);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<DevelopmentPlanDto>> GetPagedListAsync(PagedDevelopmentPlanDto input)
        {
                var result = await _developmentPlanRepository.GetPagedListAsync(input.Keyword,input.UserId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

                var list = ObjectMapper.Map<List<DevelopmentPlan>, List<DevelopmentPlanDto>>(result.Items);

                return new PagedResultDto<DevelopmentPlanDto>(result.TotalCount, list);
            }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(DevelopmentPlanDto input)
        {
            var entity = ObjectMapper.Map<DevelopmentPlanDto, DevelopmentPlan>(input);
            var result = await _developmentPlanRepository.UpdateAsync(entity);
            return result != null;
        }
        #endregion

        #endregion
    }
}
