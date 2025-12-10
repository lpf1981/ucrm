using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目模块的仓储
    /// </summary>
    public interface IProjectModuleRepository : IRepository<ProjectModule, Guid>
    {
        Task<CrmPagedResult<ProjectModule>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
