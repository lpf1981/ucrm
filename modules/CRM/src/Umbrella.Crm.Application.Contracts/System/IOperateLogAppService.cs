using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.System
{
    public interface IOperateLogAppService : IApplicationService
    {
        Task<Guid> CreateAsync(CreateOperateLogDto input);

        Task<PagedResultDto<OperateLogDto>> GetPagedListAsync(PagedOperateLogDto input);
    }
}
