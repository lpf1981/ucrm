using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserToCashHistoryRepository : IRepository<UserToCashHistory, Guid>
    {
        /// <summary>
        /// 统计数量
        /// </summary>
        /// <param name="starTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="userId">用户ID</param>
        /// <returns>返回统计数量</returns>
        Task<int> GetSumAsync(DateTime starTime, DateTime endTime, Guid userId);

        /// <summary>
        /// 获取用户提现列表记录
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页记录</returns>
        Task<UmbrellaPagedResult<UserToCashHistory>> GetPagedListAsync(Guid userId,int status, int skipCount, int maxResultCount);

        /// <summary>
        /// 提现审核
        /// </summary>
        /// <param name="id">审核数据ID</param>
        /// <param name="status">审核状态</param>
        /// <returns>返回审核结果</returns>
        Task Examine(Guid id, int status);
    }
}
