using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IStoreAuthorizationLogsRepository : IRepository<StoreAuthorizationLogs, Guid>
    {
        Task<List<StoreAuthorizationLogs>> GetByStoreAsync(Guid storeId, Guid userId);
    }
}
