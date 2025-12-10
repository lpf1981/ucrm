using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IBusinessCardRepository : IRepository<BusinessCard, Guid>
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
        Task<UmbrellaPagedResult<BusinessCard>> GetPagedListAsync(string keyword,  int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 返回用户的第一张名片
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<BusinessCard> GetBusinessCardByUserId(Guid userid);

        /// <summary>
        /// 获取租户下的名片统计数据
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<int> GetTotalAsync(Guid tenantId);

        /// <summary>
        /// 判断是否存在记录
        /// </summary>
        /// <returns></returns>
        Task<bool> IsExist(Guid userId);

    }
}
