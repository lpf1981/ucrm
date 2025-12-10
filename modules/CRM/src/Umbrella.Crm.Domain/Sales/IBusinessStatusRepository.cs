using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机状态仓储
    /// </summary>
    public interface IBusinessStatusRepository : IRepository<BusinessStatus, Guid>
    {
        /// <summary>
        /// 根据名字获取实体
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<BusinessStatus> GetAsync(string name);

        /// <summary>
        /// 根据类型和ID获取实体
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<BusinessStatus> GetByTypeIdAndId(Guid typeId, Guid id);

        /// <summary>
        /// 根据类型删除数据
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        Task DeleteByTypeId(Guid typeId);

        /// <summary>
        /// 根据类型获取列表
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        Task<List<BusinessStatus>> GetListByTypeAsync(Guid typeId);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<BusinessStatus>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
