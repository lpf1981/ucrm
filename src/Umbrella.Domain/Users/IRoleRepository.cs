using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella.Users
{
    public interface IRoleRepository : IRepository<IdentityRole, Guid>
    {
        /// <summary>
        /// 获取所有角色
        /// </summary>
        Task<List<IdentityRole>> GetAllListAsync(bool? d);

        /// <summary>
        /// 分页查询角色
        /// </summary>
        /// <param name="filter">关键字</param>
        /// <param name="skipCount">跳过的数据</param>
        /// <param name="maxResultCount">获取的数据大小</param>
        /// <returns></returns>
        Task<UmbrellaPagedResult<IdentityRole>> GetPagedListAsync(string filter, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

    }
}
