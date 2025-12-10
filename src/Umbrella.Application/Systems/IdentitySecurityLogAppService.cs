using AutoMapper.Internal.Mappers;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class IdentitySecurityLogAppService : ApplicationService, IIdentitySecurityLogAppService
    {
        #region Fields
        private readonly IIdentitySecurityLogRepository _identitySecurityLogRepository;
        #endregion

        #region Constructor
        public IdentitySecurityLogAppService(IIdentitySecurityLogRepository identitySecurityLogRepository)
        {
            _identitySecurityLogRepository = identitySecurityLogRepository;
        }
        #endregion

        #region Methods
        //[Authorize(Policy = UmbrellaPermissions.SystemManagement.IdentitySecurityLog)]
        public virtual async Task<PagedResultDto<IdentitySecurityLogDto>> GetListAsync(PagedIdentitySecurityLogDto input)
        {
             var totalCount = await _identitySecurityLogRepository.GetCountAsync(
                input.StartTime,
                input.EndTime,
                input.ApplicationName,
                input.Identity,
                input.Action,
                input.UserId,
                input.UserName,
                input.ClientId,
                input.CorrelationId);
            if (totalCount == 0)
            {
                return new PagedResultDto<IdentitySecurityLogDto>();
            }

            var list = await _identitySecurityLogRepository.GetListAsync(
                input.Sorting,
                input.MaxResultCount,
                input.SkipCount,
                input.StartTime,
                input.EndTime,
                input.ApplicationName,
                input.Identity,
                input.Action,
                input.UserId,
                input.UserName,
                input.ClientId,
                input.CorrelationId);

            return new PagedResultDto<IdentitySecurityLogDto>(totalCount, ObjectMapper.Map<List<IdentitySecurityLog>, List<IdentitySecurityLogDto>>(list));
        }
        #endregion
    }
}
