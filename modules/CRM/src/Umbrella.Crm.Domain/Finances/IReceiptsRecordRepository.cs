using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同回款记录仓储
    /// </summary>
    public interface IReceiptsRecordRepository : IRepository<ReceiptsRecord, Guid>
    {
        /// <summary>
        /// 获取收款记录列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<CrmPagedResult<ReceiptsRecordResponse>> GetPagedListAsync(string? keyword, string contractNumber, string customerName, int? contractType, int? state, int? minAmount, int? maxAmount, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <returns></returns>
        Task<List<ReceiptsRecord>> GetListByContractIdAsync(Guid contractId, List<int> auditStatus);

        Task<ReceiptsRecord> GetByNoAsync(string no);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contractId"></param>
        /// <returns></returns>
        Task<int> GetCountByContractAsync(Guid contractId);

        Task<int> GetCountByCustomerAsync(Guid userId);
    }
}
