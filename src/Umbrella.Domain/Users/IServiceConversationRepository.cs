using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IServiceConversationRepository : IRepository<ServiceConversation, Guid>
    {
        Task<List<ServiceConversation>> GetConversationList();

        Task<bool> UpdateAdminUnreadMessageCountIncrement(Guid id);
    }
}
