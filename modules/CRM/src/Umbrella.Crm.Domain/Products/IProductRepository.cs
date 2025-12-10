using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Products
{
    /// <summary>
    /// 产品仓储
    /// </summary>
    public interface IProductRepository : IRepository<Product, Guid>
    {
        /// <summary>
        /// 根据编号获取数据
        /// </summary>
        /// <param name="no"></param>
        /// <returns></returns>
        Task<Product> GetByNoAsync(string no);

        /// <summary>
        /// 统计数量
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<int> CountByCategoryId(Guid categoryId);

        /// <summary>
        /// 获取指定状态数据列表
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<List<Product>> GetListByStatusAsync(int status);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<Product>> GetPagedListAsync(string name, int? status, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<Product>> GetListAsync(List<Guid> ids);
    }
}
