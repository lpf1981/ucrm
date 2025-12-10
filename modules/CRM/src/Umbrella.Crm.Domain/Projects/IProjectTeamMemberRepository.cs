using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目团队成员仓储
    /// </summary>
    public interface IProjectTeamMemberRepository : IRepository<ProjectTeamMember, Guid>
    {
        Task<CrmPagedResult<ProjectTeamMember>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
