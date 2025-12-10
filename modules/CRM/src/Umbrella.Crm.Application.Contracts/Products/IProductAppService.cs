using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Products
{
    /// <summary>
    /// 产品业务类
    /// </summary>
    public interface IProductAppService : IApplicationService
    {
        /// <summary>
        ///  添加产品
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateProductDto input);

        /// <summary>
        /// 更新产品
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(ProductDto input);

        /// <summary>
        /// 删除产品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取产品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ProductDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<ProductDto>> GetPagedListAsync(PagedProductDto input);

        /// <summary>
        /// 根据栏目获取产品数量
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<int> GetProductByCategoryId(Guid categoryId);

        /// <summary>
        /// 根据状态获取产品列表
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<List<ProductDto>> GetProductListByStatus(int status);

        /// <summary>
        /// 验证产品
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ProductDto>> ValidProductList(List<Guid> ids);

        /// <summary>
        /// 根据ID列表获取数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ProductDto>> GetListAsync(List<Guid> ids);
    }
}
