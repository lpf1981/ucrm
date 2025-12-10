using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会仓储
    /// </summary>
    public interface ISalesOpportunitiesRepository : IRepository<SalesOpportunities, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="grade">等级</param>
        /// <param name="stage">阶段</param>
        /// <param name="saleSource">来源</param>
        /// <param name="assignorId">指派人</param>
        /// <param name="state">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        Task<CrmPagedResult<SalesOpportunities>> GetPagedListAsync(string keyword, int? grade, int? stage, int? saleSource, Guid? assignorId, int? state, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 个人指派机会列表
        /// </summary>
        /// <param name="assignorId"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<CrmPagedResult<SalesOpportunities>> AssignOpportunityList(Guid assignorId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 机会申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<CrmPagedResult<SalesOpportunities>> ApplyOpportunityList(string keyword,int? grade, int? stage, int? saleSource,Guid? assignorId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        Task ConvertToPublic(List<CustomerInfo> customer);

        /// <summary>
        /// 根据ID获取数据
        /// </summary>
        /// <param name="opportunitiesIds"></param>
        /// <returns></returns>
        Task <List<SalesOpportunities>> GetListAsync(List<Guid> opportunitiesIds);

        /// <summary>
        /// 获得分配给我的、待跟进的线索数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        Task<int> GetCountByFollow(Guid userId);

    }
}
