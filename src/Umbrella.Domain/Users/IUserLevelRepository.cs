using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserLevelRepository : IRepository<UserLevel, Guid>
    {
        Task<List<UserLevel>> GetListAsync(string name, int? status);
    }
}
