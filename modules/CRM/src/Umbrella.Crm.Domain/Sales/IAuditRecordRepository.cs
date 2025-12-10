using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 审核记录仓储
    /// </summary>
    public interface IAuditRecordRepository : IRepository<AuditRecord, Guid>
    {
    }
}
