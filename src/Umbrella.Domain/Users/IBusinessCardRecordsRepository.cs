using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    /// <summary>
    /// 查看记录
    /// </summary>
    public interface IBusinessCardRecordsRepository : IRepository<BusinessCardRecords, Guid>
    {
        /// <summary>
        /// 获取名片浏览数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetCountAsync(Guid BusinessCardId);

        /// <summary>
        /// 获取名片信息
        /// </summary>
        /// <param name="businessCardId"></param>
        /// <param name="sharedId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<BusinessCardRecords> GetAsync(Guid businessCardId, Guid? sharedId, string date);

        /// <summary>
        /// 用户是否浏览
        /// </summary>
        /// <returns></returns>
        Task<BusinessCardRecords> IsExistAsync(Guid userId, Guid businessCardId, string date);

        /// <summary>
        /// 统计今日查看量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<int> TodayViewAsync(Guid cardId, string date);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="businessCardId"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<UmbrellaPagedResult<BusinessCardRecords>> GetPagedListAsync(Guid? businessCardId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
