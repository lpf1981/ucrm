using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.AuditLogging;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public class SecurityLogAppService : ApplicationService, ISecurityLogAppService
    {
        #region Fields
        private readonly IRepository<SecurityLog, Guid> _securityLogRepository;
        #endregion

        #region Constructor
        public SecurityLogAppService(IRepository<SecurityLog, Guid> securityLogRepository)
        {
            _securityLogRepository = securityLogRepository;
        }
        #endregion

        #region Methods
        public virtual async Task<PagedResultDto<SecurityLogDto>> GetPagedListAsync(PagedAndSortedResultRequestDto input)
        {
            var totalCount = await _securityLogManager.();
            var items = await _securityLogRepository.GetPagedListAsync(
                input.SkipCount,
                input.MaxResultCount,
                input.Sorting ?? nameof(AuditLogAction.ExecutionTime)
            );

            var list = ObjectMapper.Map<List<SecurityLog>, List<SecurityLogDto>>(items);
            return new PagedResultDto<SecurityLogDto>(totalCount, list);
        }

        public virtual async Task DeleteAsync(Guid id)
        {
            await _securityLogRepository.DeleteAsync(id);
        }

        public virtual async Task DeleteAllAsync()
        {
            var allActions = await _securityLogRepository.GetListAsync();
            await _securityLogRepository.DeleteManyAsync(allActions);
        }
        #endregion
    }
}
