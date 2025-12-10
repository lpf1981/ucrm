using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 审核记录的仓储接口
    /// </summary>
    public interface IAuditDailylogRepository : IRepository<AuditDailyLog, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<CrmPagedResult<AuditDailyLog>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
