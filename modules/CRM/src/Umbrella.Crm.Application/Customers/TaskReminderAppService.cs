using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 任务提醒业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class TaskReminderAppService : UmbrellaCrmAppService, ITaskReminderAppService
    {
        #region Fields

        /// <summary>
        /// 任务提醒仓储
        /// </summary>
        private readonly ITaskReminderRepository _taskReminderRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dailyLogsRepository">工作日志</param>
        public TaskReminderAppService(
            ITaskReminderRepository taskReminderRepository)
        {
            _taskReminderRepository = taskReminderRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<TaskReminderDto>> GetPagedListAsync(PagedTaskReminderDto input)
        {

            var result = await _taskReminderRepository.GetPagedListAsync(input.Keyword, input.TaskType, input.ReceiverId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<TaskReminder>, List<TaskReminderDto>>(result.Items);

            return new PagedResultDto<TaskReminderDto>(result.TotalCount, list);

        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateTaskReminderDto input)
        {
            var data = ObjectMapper.Map<CreateTaskReminderDto, TaskReminder>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _taskReminderRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<TaskReminderDto> GetAsync(Guid id)
        {
            var result = await _taskReminderRepository.GetAsync(id);
            return ObjectMapper.Map<TaskReminder, TaskReminderDto>(result);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(TaskReminderDto input)
        {
            var entity = ObjectMapper.Map<TaskReminderDto, TaskReminder>(input);
            var result = await _taskReminderRepository.UpdateAsync(entity);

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
                await _taskReminderRepository.DeleteAsync(id);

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
