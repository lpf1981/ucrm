using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目关联文档仓储
    /// </summary>
    public interface IProjectDocumentRepository : IRepository<ProjectDocument, Guid>
    {
        Task<CrmPagedResult<ProjectDocument>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
