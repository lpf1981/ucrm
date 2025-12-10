using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 联系人与商机关联的仓储
    /// </summary>
    public interface IContactBusinessRepository : IRepository<ContactBusiness, Guid>
    {
        Task<ContactBusiness> GetAsync(Guid contactId, Guid businessId);
    }
}
