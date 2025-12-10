using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 业务状态仓储
    /// </summary>
    public interface IBusinessStatusTypeRepository : IRepository<BusinessStatusType, Guid>
    {
        /// <summary>
        /// 根据ID获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<BusinessStatusType>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<BusinessStatusType>>  GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
