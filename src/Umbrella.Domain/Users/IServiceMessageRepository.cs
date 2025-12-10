using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IServiceMessageRepository : IRepository<ServiceMessage, Guid>
    {

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="conversationId">会话ID</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<ServiceMessage>> GetPagedListAsync(Guid? conversationId, DateTime? startDate, DateTime? endDate, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="conversationId">会话ID</param>
        /// <param name="userType">用户类型</param>
        /// <param name="readStatus">读取状态</param>
        /// <returns>返回列表</returns>
        Task<List<ServiceMessage>> GetListAsync(Guid conversationId, int userType, bool readStatus);

        /// <summary>
        /// 批量更新状态
        /// </summary>
        /// <param name="ids">ID列表</param>
        /// <param name="readStatus">阅读状态</param>
        /// <returns无返回值></returns>
        Task UpdateReadStatusBatchByIds(List<Guid> ids, bool readStatus);
    }
}
