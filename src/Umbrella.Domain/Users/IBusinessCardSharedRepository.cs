using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IBusinessCardSharedRepository : IRepository<BusinessCardShared, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        Task<UmbrellaPagedResult<BusinessCardShared>> GetPagedListAsync(string keyword,int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="cardId"></param>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<BusinessCardShared> GetBusinessCardSharedAsync(Guid cardId, Guid userId, string date, Guid? forwardUserId);

        /// <summary>
        /// 统计今日分享量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<int> TodayShare(Guid cardId, string date);

        /// <summary>
        /// 分享名片
        /// </summary>
        /// <param name="cardId"></param>
        /// <returns></returns>
        Task<int> UserShare(Guid cardId);

    }
}
