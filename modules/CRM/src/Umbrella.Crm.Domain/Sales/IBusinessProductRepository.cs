using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机产品关联仓储
    /// </summary>
    public interface IBusinessProductRepository : IRepository<BusinessProduct, Guid>
    {
    }
}
