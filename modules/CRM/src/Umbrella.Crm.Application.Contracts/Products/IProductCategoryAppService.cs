using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Products
{
    /// <summary>
    ///  产品导航业务类
    /// </summary>
    public interface IProductCategoryAppService : IApplicationService
    {
        /// <summary>
        /// 创建产品分类
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync( CreateProductCategoryDto input);

        /// <summary>
        /// 更新产品分类
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(ProductCategoryDto input);

        /// <summary>
        /// 删除产品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获得产品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ProductCategoryDto> GetAsync(Guid id);

        /// <summary>
        /// 获得产品分类列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<ProductCategoryDto>> GetListAsync(ProductCategoryRequestDto input);

        /// <summary>
        /// 获得产品分类列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ProductCategoryDto>> GetListAsync(List<Guid> ids);

    }
}
