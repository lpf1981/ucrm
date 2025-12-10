using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public interface IRoleMenuRepository : IRepository<RoleMenu, Guid>
    {
        Task<List<RoleMenu>> GetListByRoleId(Guid roleId);

        Task<List<RoleMenu>> GetListByRoleIds(List<Guid> roleIds);

        Task<List<RoleMenu>> GetListByMenuId(Guid menuId);

        Task DeleteListByRoleIdAndMenuIds(Guid roleId, List<Guid> menuIds);

        Task DeleteListByMenuId(Guid menuId);

        Task DeleteListByRoleId(Guid roleId);

        Task DeleteListByRoleIds(List<Guid> roleIds);
    }
}
