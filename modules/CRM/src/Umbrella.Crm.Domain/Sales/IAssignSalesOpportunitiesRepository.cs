using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会分配仓储
    /// </summary>
    public interface IAssignSalesOpportunitiesRepository : IRepository<AssignSalesOpportunities, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        Task<CrmPagedResult<AssignSalesOpportunities>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
