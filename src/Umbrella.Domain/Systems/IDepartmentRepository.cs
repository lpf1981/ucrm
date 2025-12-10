using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public interface IDepartmentRepository : IRepository<Department, Guid>
    {
        Task<List<Department>> GetListAsync(string name, int? status);

        Task<Department?> GetByParentIdAndName(Guid parentId, string name);

        Task<int> GetCountByParentId(Guid parentId);

        Task<List<Department>> GetListByParentId(List<Guid> parentIds);

        Task<List<Department>> GetListAsync(List<Guid>ids);

        Task<List<Department>> GetListByLeaderUserId(Guid id);

    }
}
