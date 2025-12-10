using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机仓储
    /// </summary>
    public interface IBusinessRepository : IRepository<Business, Guid>
    {
        Task<int> GetCountByStatusAsync(Guid statusId);

        Task<int> GetCountByStatusTypeIdAsync(Guid typeId);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="customerId"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<Business>> GetPagedListAsync(string keyword,int? sceneType, Guid? customerId, Guid? userId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        Task<List<BusinessSimpleVO>> GetSimpleListAsync(string name, int? dataType, Guid? businessId, Guid userId);
    }
}
