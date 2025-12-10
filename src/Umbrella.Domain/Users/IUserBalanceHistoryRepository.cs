using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserBalanceHistoryRepository : IRepository<UserBalanceHistory, Guid>
    {
        /// <summary>
        /// 统计数量
        /// </summary>
        /// <param name="starTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="userId">用户ID</param>
        /// <returns>返回统计值</returns>
        Task<int> GetSumAsync(DateTime? starTime, DateTime? endTime, Guid userId);

        /// <summary>
        /// 余额变动记录
        /// </summary>
        /// <param name="userId">当前用户id,当是店铺的时候，取店铺创始人的userId</param>
        /// <param name="type">类型</param>
        /// <param name="money">金额，永远是正的</param>
        /// <param name="sourceId">资源id</param>
        /// <param name="cateMoney">服务费金额 (提现)</param>
        /// <returns></returns>
        Task<UserBalanceHistory> Change(Guid userId, int type, int money, Guid sourceId, int cateMoney = 0);

        /// <summary>
        /// 获取用户的邀请佣金
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回佣金</returns>
        Task<int> GetInviteCommission(Guid userId);

    }
}
