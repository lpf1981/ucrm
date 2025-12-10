using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.System
{
    public interface ICustomerConfigAppService : IApplicationService
    {
        /// <summary>
        ///  添加数据
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回添加成功的数据</returns>
        Task<Guid> CreateAsync(CreateCustomerConfigDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<CustomerConfigDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        Task<bool> UpdateAsync(CustomerConfigDto input);

        /// <summary>
        /// 获取精简数据
        /// </summary>
        /// <returns></returns>
        Task<List<CustomerConfigSimpleVO>> GetSimpleListAsync(Guid userId);

        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页列表</returns>
        Task<PagedResultDto<CustomerConfigDto>> GetPagedListAsync(PagedCustomerConfigDto search);
    }
}
