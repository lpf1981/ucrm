using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserInvoiceHistoryRepository : IRepository<UserInvoiceHistory, Guid>
    {
    }
}
