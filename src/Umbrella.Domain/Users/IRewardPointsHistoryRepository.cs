using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    /// <summary>
    ///  积分的仓储接口
    /// </summary>
    public interface IRewardPointsHistoryRepository : IRepository<RewardPointsHistory, Guid>
    {
        /// <summary>
        /// 分页查询奖励积分历史记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<RewardPointsHistory>> GetPagedListAsync(Guid userId, Guid? storeId, Guid? orderId, int? pointType, bool showNotActivated, DateTime? startTime, DateTime? endTime, int skipCount, int maxResultCount, string sorting = "", bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 查询所有的记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回数据 列表</returns>
        Task<List<RewardPointsHistory>> GetAllListAsync(Guid userId, Guid storeId, Guid? orderId, int? pointType, DateTime? startTime, DateTime? endTime, bool showNotActivated);

        /// <summary>
        /// 获得奖励积分余额
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="storeId">店铺ID</param>
        /// <returns>余额</returns>
        Task<int> GetRewardPointsBalance(Guid customerId, Guid storeId);

        /// <summary>
        /// 每个订单获得减少的奖励积分余额
        /// </summary>
        /// <param name="rewardPointsBalance">奖励积分余额</param>
        /// <returns>减少的余额</returns>
        Task<int> GetReducedPointsBalance(int rewardPointsBalance);

        /// <summary>
        /// 添加奖励积分历史记录
        /// </summary>
        /// <param name="customer">用户</param>
        /// <param name="points">要添加的点数</param>
        /// <param name="storeId">店铺ID</param>
        /// <param name="message">消息</param>
        /// <param name="usedWithOrder">兑换（消费）积分作为付款的顺序</param>
        /// <param name="usedAmount">使用量</param>
        /// <param name="activatingDate">激活奖励积分的日期和时间；为空则立即激活</param>
        /// <param name="endDate">奖励积分不再有效的日期和时间；传递null以添加日期无条件点数</param>
        /// <returns>奖励积分历史记录条目标识符</returns>
        Task<Guid> AddRewardPointsHistoryEntry(
            Guid userId,
            int points,
            Guid storeId,
            string message = "",
            Guid? usedWithOrder = null,
            int usedAmount = 0,
            DateTime? activatingDate = null,
            DateTime? endDate = null);

        /// <summary>
        /// 当天是否存在数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="type">数据类型</param>
        /// <returns>存在返回true,否则false</returns>
        Task<bool> IsExistForToday(Guid userId, RewardPointTypes type);


    }
}
