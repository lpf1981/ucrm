using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会跟踪日志仓储
    /// </summary>
    public interface IFollowUpRecordRepository : IRepository<FollowUpRecord, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        Task<CrmPagedResult<FollowUpRecord>> GetPagedListAsync(Guid? bizId,int? bizType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据类型和ID获取列表
        /// </summary>
        /// <param name="logsType"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<FollowUpRecord>> GetListAsync(int logsType, List<Guid> ids);
    }
}
