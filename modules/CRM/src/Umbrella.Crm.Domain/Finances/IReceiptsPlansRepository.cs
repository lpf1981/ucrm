using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    ///  合同回款计划仓储
    /// </summary>
    public interface IReceiptsPlansRepository : IRepository<ReceiptsPlans, Guid>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="contractId"></param>
        /// <returns></returns>
        Task<ReceiptsPlans> GetByContractAsync(Guid contractId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="receivableId"></param>
        /// <returns></returns>
        Task<ReceiptsPlans> UpdateAsync(Guid id, Guid receivableId);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="contractNo"></param>
        /// <param name="contractId"></param>
        /// <param name="remindType"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<ReceiptsPlans>> GetPagedListAsync(Guid? customerId, string? contractNo, Guid? contractId, int? remindType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<int> GetReceivablePlanCountByRemind(Guid userId);
    }
}
