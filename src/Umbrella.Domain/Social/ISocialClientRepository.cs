using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Social
{
    public interface ISocialClientRepository : IRepository<SocialClient, Guid>
    {
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="socialType">社交类型</param>
        /// <param name="userType">用户类型</param>
        /// <returns>返回数据</returns>
        Task<SocialClient> GetAsync(int socialType, int userType);

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="name">应用名</param>
        /// <param name="socialType">社交类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="clientId">客户段ID</param>
        /// <param name="status">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns></returns>
        Task<UmbrellaPagedResult<SocialClient>> GetPagedListAsync(string name, int? socialType, int? userType, string? clientId, int? status, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
