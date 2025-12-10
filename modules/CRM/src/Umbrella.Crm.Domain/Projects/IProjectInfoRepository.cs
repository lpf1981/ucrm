using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目信息仓储
    /// </summary>
    public interface IProjectInfoRepository : IRepository<ProjectInfo, Guid>
    {
        Task<CrmPagedResult<ProjectInfo>> GetPagedListAsync(string keyword, Guid? userId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        Task<List<ProjectInfo>> SearchProject(string key);
    }
}
