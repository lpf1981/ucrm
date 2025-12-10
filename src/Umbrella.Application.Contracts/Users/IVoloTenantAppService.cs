using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.TenantManagement;
using Volo.Abp.MultiTenancy;
using System.Collections.Generic;

namespace Umbrella.Users
{
    public interface IVoloTenantAppService : IApplicationService
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<TenantListModel>> GetPagedListAsync(PagedTenantDto input);

        /// <summary>
        /// 根据租户名查找租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        Task<TenantInfoDto> FindTenantByNormailizedNameAsync(string input);
        
        /// <summary>
        /// 获取租户信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<TenantInfoDto> GetAsync(Guid input);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<TenantInfoDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 添加新租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<TenantDto> CreateAsync(CreateTenantDto input);

        /// <summary>
        /// 更新租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<TenantDto> UpdateAsync(UpdateTenantDto input);

        Task<bool> DeleteAsync(Guid input);

        Task<string> GetDefaultConnectionStringAsync(Guid input);

        Task<bool> UpdateDefaultConnectionStringAsync(UpdateConnectionStringDto input);

        Task<bool> DeleteDefaultConnectionStringAsync(Guid input);

        /// <summary>
        /// 根据域名查找租户信息
        /// </summary>
        /// <param name="website"></param>
        /// <returns></returns>
        Task<TenantInfoDto> FindByWebsite(string website);
    }
}
