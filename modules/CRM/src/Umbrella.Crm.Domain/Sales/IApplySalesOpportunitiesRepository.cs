using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请仓储
    /// </summary>
    public interface IApplySalesOpportunitiesRepository : IRepository<ApplySalesOpportunities, Guid>
    {

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="opportunityId">机会ID</param>
        /// <param name="state">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns></returns>
        Task<CrmPagedResult<ApplySalesOpportunities>> GetPagedListAsync(Guid? opportunityId, int? state,int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据申请人ID获取申请信息
        /// </summary>
        /// <param name="opportunityId">机会ID</param>
        /// <param name="applyerID">申请人ID</param>
        /// <returns>申请机会</returns>
        Task<ApplySalesOpportunities> GetOpportunityByUser(Guid opportunityId, Guid applyerID);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="opportunityId"></param>
        /// <returns></returns>
        Task<List<ApplySalesOpportunities>> GetByOpportunitiesId(Guid opportunityId, CrmStatusTypes? status);

        ///// <summary>
        ///// 拒绝
        ///// </summary>
        ///// <param name="opportunitiyId">操作记录ID</param>
        ///// <param name="remarks">备注</param>
        ///// <returns>操作成功返回true,否则false</returns>
        //Task<bool> RefuseAssign(Guid opportunitiyId, Guid applyerId, string remarks);
    }
}
