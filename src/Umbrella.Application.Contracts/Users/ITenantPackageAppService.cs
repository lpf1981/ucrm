using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    public interface ITenantPackageAppService : IApplicationService
    {
        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> InstallAsync(CreateTenantPackageDto input);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input"></param>
        /// <exception cref="Exception"></exception>
        Task<bool> UpdateAsync(TenantPackageDto input);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<TenantPackageDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<TenantPackageDto>> GetPagedListAsync(PagedTenantPackageDto input);

        /// <summary>
        /// 根据状态获取数据
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<List<TenantPackageDto>> GetTenantPackageListByStatus(int status);

        /// <summary>
        /// 根据ID获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<TenantPackageDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 获取套餐名
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<string> GetPackageNameAsync(Guid id);


    }
}
