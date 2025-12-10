using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Statistics;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserInformationRepository : IRepository<UserInformation, Guid>
    {
        /// <summary>
        /// 获取用户下级用户
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回下级列表</returns>
        Task<List<Guid>> GetSubordinateId(Guid userId);

        Task<List<MemberAreaStatisticsModel>> GetSummaryListByAreaIdAsync();

        Task<List<MemberSexStatisticsModel>> GetSummaryListBySexAsync();

        Task<List<MemberTerminalStatisticsModel>> GetSummaryListByRegisterTerminalAsync();

        Task<int> GetUserCountAsync(DateTime? beginTime, DateTime? endTime);
        Task<int> GetVisitUserCountAsync(int? userType,DateTime? beginTime, DateTime? endTime);

        Task<int> GetIpCountAsync(int? userType, DateTime? beginTime, DateTime? endTime);
        Task<List<MemberRegisterCountModel>> GetListByCreateTimeBetweenAsync(DateTime beginTime, DateTime endTime);
    }
}
