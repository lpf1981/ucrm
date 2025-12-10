using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 流水账单仓储
    /// </summary>
    public interface IWaterBillsRepository : IRepository<WaterBills, Guid>
    {
    }
}
