using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会跟踪日志业务类
    /// </summary>
    public interface IFollowUpRecordAppService : IApplicationService
    {
        /// <summary>
        /// 插入跟进记录
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回数据ID</returns>
        Task<Guid> CreateAsync(CreateFollowUpRecordDto input);
        Task<bool> DeleteAsync(Guid id, Guid userId);

        /// <summary>
        /// 删除数据（类型和ID)
        /// </summary>
        /// <param name="logsType"></param>
        /// <param name="opportunityId"></param>
        /// <returns></returns>
        Task DeleteAsync(int logsType, Guid opportunityId);

        Task<FollowUpRecordDto> GetAsync(Guid id);

        Task<PagedResultDto<FollowUpRecordDto>> GetPagedListAsync(PagedFollowUpRecordDto input);

        Task<List<FollowUpRecordDto>> GetListAsync(int logsType, List<Guid> ids);
    }
}
