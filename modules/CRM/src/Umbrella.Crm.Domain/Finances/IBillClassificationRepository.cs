using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 票据分类仓储
    /// </summary>
    public interface IBillClassificationRepository : IRepository<BillClassification, Guid>
    {
        Task<CrmPagedResult<BillClassification>> GetPagedListAsync(string? keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
