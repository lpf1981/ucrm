using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.TenantManagement;

namespace Umbrella.Users
{
    public interface ITenantPackageRepository : IRepository<TenantPackage, Guid>
    {
        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> IsExist(Guid id);

        /// <summary>
        /// 检查是否被使用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> ValidateUsed(Guid id,Guid? tenantId);

        /// <summary>
        /// 获取租户关联的套餐
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        Task<TenantPackage?> GetPackageIdForTenant(Guid tenantId);

        /// <summary>
        /// 分页加载申请记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<TenantPackage>> GetPagedListAsync(string? name,int? status,string? remark, DateTime? startTime,DateTime? endTime, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
