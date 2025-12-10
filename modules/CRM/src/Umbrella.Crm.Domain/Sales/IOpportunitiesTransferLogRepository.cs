using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 机会转移记录实体仓储
    /// </summary>
    public interface IOpportunitiesTransferLogRepository : IRepository<OpportunitiesTransferLog, Guid>
    {
    }
}
