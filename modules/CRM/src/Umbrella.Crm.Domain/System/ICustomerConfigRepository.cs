using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.System
{
    /// <summary>
    /// 客户配置信息仓储
    /// </summary>
    public interface ICustomerConfigRepository : IRepository<CustomerConfig, Guid>
    {
        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<CustomerConfig>> GetPagedListAsync(int? type, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据用户ID，部门ID，类型获取列表
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="depId"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        Task<List<CustomerConfigSimpleVO>> GetSimpleListAsync(Guid? userId, Guid? depId, int? dataType);
    }
}
