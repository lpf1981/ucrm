using System;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserCompamyInfoRepository : IRepository<UserCompamyInfo, Guid>
    {
    }
}
