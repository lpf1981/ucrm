using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Social
{
    public interface ISocialUserBindRepository : IRepository<SocialUserBind, Guid>
    {
        Task DeleteAsync(int userType, Guid userId, int socialType);

        Task DeleteAsync(int userType, Guid socialUserId);

        Task<SocialUserBind> GetAsync(int userType, Guid socialUserId);

        Task<List<SocialUserBind>> GetListAsync(Guid userId, int userType);

        Task<SocialUserBind> GetAsync(Guid userId, int userType, int socialType);
    }
}
