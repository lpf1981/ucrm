using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Products
{
    /// <summary>
    /// 产品分类仓储
    /// </summary>
    public interface IProductCategoryRepository : IRepository<ProductCategory, Guid>
    {
        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parentId"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        Task<List<ProductCategory>> GetListAsync(string name, Guid? parentId, DateTime? createTime);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ProductCategory>> GetListAsync(List<Guid> ids);

    }
}
