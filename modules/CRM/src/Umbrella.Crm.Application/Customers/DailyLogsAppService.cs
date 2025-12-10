using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 工作报告业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class DailyLogsAppService : UmbrellaCrmAppService, IDailyLogsAppService
    {
        #region Fields

        /// <summary>
        /// 工作日志仓储
        /// </summary>
        private readonly IDailyLogsRepository _dailyLogsRepository;

        /// <summary>
        /// 工作日志审核仓储
        /// </summary>
        private readonly IAuditDailylogRepository _auditDailyLogRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dailyLogsRepository">工作日志</param>
        /// <param name="auditDailyLogRepository">审核日志</param>
        public DailyLogsAppService(
            IDailyLogsRepository dailyLogsRepository,
            IAuditDailylogRepository auditDailyLogRepository)
        {
            _dailyLogsRepository = dailyLogsRepository;
            _auditDailyLogRepository = auditDailyLogRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<DailyLogsDto>> GetPagedListAsync(PagedDailyLogDto input)
        {
            var result = await _dailyLogsRepository.GetPagedListAsync(input.CreaterId, input.ReceiverId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<DailyLogs>, List<DailyLogsDto>>(result.Items);

            return new PagedResultDto<DailyLogsDto>(result.TotalCount, list);
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateDailyLogsDto input)
        {
            var data = ObjectMapper.Map<CreateDailyLogsDto, DailyLogs>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _dailyLogsRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<DailyLogsDto> GetAsync(Guid id)
        {
            var result = await _dailyLogsRepository.GetAsync(id);
            return ObjectMapper.Map<DailyLogs, DailyLogsDto>(result);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(DailyLogsDto input)
        {
            var entity = ObjectMapper.Map<DailyLogsDto, DailyLogs>(input);
            var result = await _dailyLogsRepository.UpdateAsync(entity);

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
                await _dailyLogsRepository.DeleteAsync(id);
                return true;
            }
            catch
            {

                return false;
            }

        }
        #endregion

        #region 工作日志审核

        /// <summary>
        /// 工作日志审核
        /// </summary>
        /// <param name="input">审核的数据信息</param>
        /// <returns>返回审核的日志信息</returns>
        public async Task<bool> AuditDailyLogsAsync(AuditDailyLogDto input)
        {
            var entity = ObjectMapper.Map<AuditDailyLogDto, AuditDailyLog>(input);
            var result = await _auditDailyLogRepository.InsertAsync(entity);
            return result.Id != Guid.Empty;
        }
        #endregion

        #endregion
    }
}
