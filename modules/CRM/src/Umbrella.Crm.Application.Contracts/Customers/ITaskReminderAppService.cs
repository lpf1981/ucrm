using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 任务提醒业务类
    /// </summary>
    public interface ITaskReminderAppService : IApplicationService
    {
        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<TaskReminderDto>> GetPagedListAsync(PagedTaskReminderDto input);

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        Task<Guid> CreateAsync(CreateTaskReminderDto input);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        Task<TaskReminderDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(TaskReminderDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
    }
}
