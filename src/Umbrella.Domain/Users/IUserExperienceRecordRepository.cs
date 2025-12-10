using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IUserExperienceRecordRepository : IRepository<UserExperienceRecord, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="businessId">业务ID</param>
        /// <param name="businessType">业务类型</param>
        /// <param name="title">标题</param>
        /// <param name="startDate">开始时间（创建）</param>
        /// <param name="endDate">结束时间（创建）</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<UserExperienceRecord>> GetPagedListAsync(Guid? userId, string? businessId,int? businessType,string title, DateTime? startDate, DateTime? endDate, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
