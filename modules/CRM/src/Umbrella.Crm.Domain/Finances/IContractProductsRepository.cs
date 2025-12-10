using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同和产品关联仓储
    /// </summary>
    public interface IContractProductsRepository : IRepository<ContractProducts, Guid>
    {
    }
}
