using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.AuditLogging;

namespace Umbrella.Systems
{
    //[Authorize(Policy = UmbrellaPermissions.SystemManagement.AuditLog)]
    [RemoteService(IsEnabled = false)]
    public class AuditLogAppService : ApplicationService, IAuditLogAppService
    {
        #region Fields
        private readonly IAuditLogRepository _auditLogRepository;
        #endregion

        #region Constructor
        public AuditLogAppService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 分页查询审计日志
        /// </summary>
        //[Authorize(Policy = UmbrellaPermissions.SystemManagement.AuditLog)]
        public virtual async Task<PagedResultDto<AuditLogDto>> GetListAsync(PagedAuditLogDto input)
        {
            var totalCount = await _auditLogRepository.GetCountAsync(
                input.StartDate,
                input.EndDate,
                input.HttpMethod,
                input.Url,
                null,
                input.UserId,
                input.UserName,
                input.ApplicationName,
                input.ClientIpAddress,
                input.CorrelationId,
                input.MaxExecutionDuration,
                input.MinExecutionDuration,
                input.HasException,
                input.HttpStatusCode);
            if (totalCount == 0)
            {
                return new PagedResultDto<AuditLogDto>();
            }

            var list = await _auditLogRepository.GetListAsync(
                input.Sorting,
                input.MaxResultCount,
                input.SkipCount,
                input.StartDate,
                input.EndDate,
                input.HttpMethod,
                input.Url,
                null,
                input.UserId,
                input.UserName,
                input.ApplicationName,
                input.ClientIpAddress,
                input.CorrelationId,
                input.MaxExecutionDuration,
                input.MinExecutionDuration,
                input.HasException,
                input.HttpStatusCode,
                true);

            return new PagedResultDto<AuditLogDto>(totalCount, ObjectMapper.Map<List<AuditLog>, List<AuditLogDto>>(list));
        }
        #endregion
    }
}
