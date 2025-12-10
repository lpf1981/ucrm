using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 工作计划业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class WorkPlanAppService : UmbrellaCrmAppService, IWorkPlanAppService
    {
        #region Fields

        /// <summary>
        /// 工作计划仓储
        /// </summary>
        private readonly IWorkPlanRepository _workPlanRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dailyLogsRepository">工作日志</param>
        public WorkPlanAppService(
            IWorkPlanRepository workPlanRepository)
        {
            _workPlanRepository = workPlanRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<WorkPlanDto>> GetPagedListAsync(PagedWorkPlanDto input)
        {
            var result = await _workPlanRepository.GetPagedListAsync(input.Keyword, input.UserId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<WorkPlan>, List<WorkPlanDto>>(result.Items);

            return new PagedResultDto<WorkPlanDto>(result.TotalCount, list);
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateWorkPlanDto input)
        {
            var data = ObjectMapper.Map<CreateWorkPlanDto, WorkPlan>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _workPlanRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<WorkPlanDto> GetAsync(Guid id)
        {
            var result = await _workPlanRepository.GetAsync(id);
            return ObjectMapper.Map<WorkPlan, WorkPlanDto>(result);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(WorkPlanDto input)
        {
            var entity = ObjectMapper.Map<WorkPlanDto, WorkPlan>(input);
            var result = await _workPlanRepository.UpdateAsync(entity);

            return true;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                await _workPlanRepository.DeleteAsync(id);

                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #endregion
    }
}
