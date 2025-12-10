using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Statistics
{
    public interface IUserStatisticsAppService : IApplicationService
    {
        Task<List<MemberAreaStatisticsModel>> GetSummaryListByAreaIdAsync();

        Task<List<MemberSexStatisticsModel>> GetSummaryListBySexAsync();

        Task<List<MemberTerminalStatisticsModel>> GetSummaryListByRegisterTerminalAsync();

        Task<int> GetUserCountAsync(DateTime? beginTime, DateTime? endTime);
        Task<int> GetVisitUserCountAsync(int? userType, DateTime? beginTime, DateTime? endTime);
        Task<int> GetIpCountAsync(int? userType, DateTime? beginTime, DateTime? endTime);
        Task<List<MemberRegisterCountModel>> GetListByCreateTimeBetweenAsync(DateTime beginTime, DateTime endTime);
    }
}
