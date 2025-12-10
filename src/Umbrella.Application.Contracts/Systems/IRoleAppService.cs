using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Systems
{
    public interface IRoleAppService : IApplicationService
    {
        Task<ListResultDto<AbpRoleDto>> AllListAsync();

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<AbpRoleDto>> GetPagedListAsync(PagedRoleDto input);

        Task<IdentityRoleDto> CreateAsync(IdentityRoleCreateDto input);

        Task<IdentityRoleDto> UpdateAsync(Guid id,IdentityRoleUpdateDto input);

        Task<bool> DeleteAsync(Guid input);

        Task<bool> DeleteAsync(List<Guid> input);

        Task<AbpRoleDto> GetAsync(Guid input);

        Task<IdentityRoleDto> FindByNormalizedNameAsync(string normalizedName);
    }
}
