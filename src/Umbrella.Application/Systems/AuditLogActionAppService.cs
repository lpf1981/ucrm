using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.AuditLogging;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public class AuditLogActionAppService : ApplicationService, IAuditLogActionAppService
    {
        #region Fields
        private readonly IRepository<AuditLogAction, Guid> _auditLogActionRepository;
        #endregion

        #region Constructor
        public AuditLogActionAppService(IRepository<AuditLogAction, Guid> auditLogActionRepository)
        {
            _auditLogActionRepository = auditLogActionRepository;
        }
        #endregion

        #region Methods
        public virtual async Task<PagedResultDto<AuditLogActionDto>> GetPagedListAsync(PagedAndSortedResultRequestDto input)
        {
            var totalCount = await _auditLogActionRepository.GetCountAsync();
            var items = await _auditLogActionRepository.GetPagedListAsync(
                input.SkipCount,
                input.MaxResultCount,
                input.Sorting ?? nameof(AuditLogAction.ExecutionTime)
            );

            var list = ObjectMapper.Map<List<AuditLogAction>, List<AuditLogActionDto>>(items);
            return new PagedResultDto<AuditLogActionDto>(totalCount, list);
        }

        public virtual async Task DeleteAsync(Guid id)
        {
            await _auditLogActionRepository.DeleteAsync(id);
        }

        public virtual async Task DeleteAllAsync()
        {
            var allActions = await _auditLogActionRepository.GetListAsync();
            await _auditLogActionRepository.DeleteManyAsync(allActions);
        }
        #endregion
    }
}
