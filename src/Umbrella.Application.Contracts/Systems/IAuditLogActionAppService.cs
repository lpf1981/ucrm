using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IAuditLogActionAppService : IApplicationService
    {
        Task<PagedResultDto<AuditLogActionDto>> GetPagedListAsync(PagedAndSortedResultRequestDto input);

        Task DeleteAsync(Guid id);

        Task DeleteAllAsync();

    }
}
