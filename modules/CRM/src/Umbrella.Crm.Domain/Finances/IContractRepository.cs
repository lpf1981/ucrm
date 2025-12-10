using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同仓储接口
    /// </summary>
    public interface IContractRepository : IRepository<Contract, Guid>
    {
        /// <summary>
        /// 是否存在指定合同
        /// </summary>
        /// <param name="contractSN">合同编号</param>
        /// <returns>存在返回True, 否则False</returns>
        Task<bool> IsExist(string contractSN);

        Task<bool> IsExist(Guid businessId);

        /// <summary>
        /// 审核指定合同
        /// </summary>
        /// <param name="contractId">合同编号</param>
        /// <param name="remarks">结果</param>
        /// <param name="isEffective">是否生效</param>
        /// <returns>操作成功返回True,否则False</returns>
        Task<bool> AuditContract(Guid contractId, string remarks, bool isEffective);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<Contract>> GetAllList(string? keyword,int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="contractNumber"></param>
        /// <param name="MinAmount"></param>
        /// <param name="maxAmount"></param>
        /// <param name="customerName"></param>
        /// <param name="contractType"></param>
        /// <param name="state"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<Contract>> GetPagedListAsync(string? keyword, string? contractNumber, int? MinAmount, int? maxAmount, Guid? customerId, string? customerName, Guid? businessId, int? contractType, int? state, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        Task<int> GetAuditContractCount(Guid userId);

        Task<int> GetCountByRemind(Guid userId, int day);

        Task<List<Contract>> GetByCustomerAsync(Guid customerId);
    }
}
