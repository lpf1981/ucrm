using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请业务类
    /// </summary>
    public interface IApplySalesOpportunitiesAppService : IApplicationService
    {
        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会申请的信息</param>
        /// <returns>返回添加成功的数据</returns>
        Task<Guid> CreateAsync(CreateApplySalesOpportunitiesDto input);

        /// <summary>
        /// 删除申请机会
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        Task DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ApplySalesOpportunitiesDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        Task<bool> UpdateAsync(ApplySalesOpportunitiesDto input);

        /// <summary>
        /// 指派机会
        /// </summary>
        /// <param name="receiverId">申请人</param>
        /// <param name="opportunitiesId">申请记录ID</param>
        /// <returns>无返回值</returns>
        Task AssignSaleOpportunity(Guid receiverId, List<Guid> opportunitiesId);

        /// <summary>
        /// 审核申请
        /// </summary>
        /// <param name="applyLogsId">申请记录ID</param>
        /// <returns>通过返回true,否则false</returns>
        Task<bool> AuditApply(Guid applyLogsId, Guid auditerId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<ApplySalesOpportunitiesDto>> GetPagedListAsync(PagedApplySalesOpportunitiesDto input);

        /// <summary>
        /// 是否存在指定的申请
        /// </summary>
        /// <param name="opportunityId">操作ID</param>
        /// <param name="applyerID">申请ID</param>
        /// <returns>返回对应结果</returns>
        Task<ApplySalesOpportunitiesDto> GetOpportunityByUser(Guid opportunityId, Guid applyerID);

        /// <summary>
        /// 拒绝
        /// </summary>
        /// <param name="opportunitiyId">操作记录ID</param>
        /// <param name="remarks">备注</param>
        /// <returns>操作成功返回true,否则false</returns>
        Task<bool> RefuseAssign(Guid opportunitiyId, string remarks);

        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会申请的信息</param>
        /// <returns>返回添加成功的数据</returns>
        Task<ApplySalesOpportunitiesDto> ApplyOpportunities(CreateApplySalesOpportunitiesDto input);
    }
}
