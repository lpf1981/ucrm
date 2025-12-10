using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 机会和用户映射关系仓储
    /// </summary>
    public interface IOpportunitiesRelationshipRepository : IRepository<OpportunitiesRelationship, Guid>
    {
        Task<OpportunitiesRelationship> GetAsync(Guid opportunitiesId, Guid? userId, int? opportunitiesType);

        Task<List<OpportunitiesRelationship>> GetListAsync(int opportunitiesType, Guid? opportunitiesId, int? level, Guid? userId);

        Task DeleteAsync(int opportunitiesType, Guid opportunitiesId);

        Task<List<OpportunitiesRelationship>> GetListAsync(List<Guid> ids);
    }
}
