using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.System
{
    /// <summary>
    /// 操作日志仓储
    /// </summary>
    public interface IOperateLogRepository : IRepository<OperateLog, Guid>
    {
        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="dataId"></param>
        /// <param name="dataType"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<OperateLog>> GetPagedListAsync(Guid? dataId, int? dataType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
