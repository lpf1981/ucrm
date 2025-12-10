using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public interface IOrganizationPostRepository : IRepository<OrganizationPost, Guid>
    {
        Task<List<OrganizationPost>> GetListAsync(List<Guid>? ids, List<int>? statuses);

        Task<UmbrellaPagedResult<OrganizationPost>> GetPagedListAsync(string? code,string? name,int? status,DateTime? startDate,DateTime? endDate,int maxResultCount = 10,int skipCount = 0,string sorting="",bool includeDetails = false,CancellationToken cancellationToken = default);

        Task<OrganizationPost?> GetByName(string name);

        Task<OrganizationPost?> GetByCode(string code);

    }
}
