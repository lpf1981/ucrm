using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.TenantManagement;

namespace Umbrella.Users
{
    public interface IVoloTenantRepository : IRepository<Tenant, Guid>
    {
    }
}
