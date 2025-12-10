using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface ITenantExtendedRepository : IRepository<TenantExtended, Guid>
    {
        /// <summary>
        /// 分页加载申请记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<TenantListModel>> GetPagedListAsync(string? name, int skipCount, int maxResultCount, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 查询租户关联的数据
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        Task<TenantExtended?> GetExtendedByTenantIdAsync(Guid tenantId);

    }
}
