using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Social
{
    public interface ISocialUserRepository : IRepository<SocialUser, Guid>
    {
        Task<SocialUser> GetAsync(int type, string code, string state);

        Task<SocialUser> GetAsync(int type, string openid);

        Task<List<SocialUser>> GetListAsync(List<Guid> ids);

        Task<UmbrellaPagedResult<SocialUser>> GetPagedListAsync(int? type, string? nickname, string? openid, DateTime? startDate, DateTime? endDate, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
