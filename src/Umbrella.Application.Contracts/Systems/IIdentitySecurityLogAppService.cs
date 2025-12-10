using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{

    public interface IIdentitySecurityLogAppService : IApplicationService
    {
        /// <summary>
        /// 分页获取登录日志
        /// </summary>
        Task<PagedResultDto<IdentitySecurityLogDto>> GetListAsync(PagedIdentitySecurityLogDto input);
    }
}
