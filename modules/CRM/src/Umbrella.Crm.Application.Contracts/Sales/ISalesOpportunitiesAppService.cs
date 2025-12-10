/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会的业务接口
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200417
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: UCrm.Application.Sales
* │　类    名：SalesOpportunitiesService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会的业务接口
    /// </summary>
    public interface ISalesOpportunitiesAppService : IApplicationService
    {
        /// <summary>
        /// 查询申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页列表</returns>
        Task<PagedResultDto<SalesOpportunitiesDto>> GetPagedListAsync(PagedSalesOpportunitiesDto search);

        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会信息</param>
        /// <returns>返回添加成功的数据</returns>
        Task<Guid> CreateAsync(CreateSalesOpportunitiesDto input);

        /// <summary>
        /// 删除申请机会
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<SalesOpportunitiesDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        Task<bool> UpdateAsync(SalesOpportunitiesDto input);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<PagedResultDto<SalesOpportunitiesDto>> AssignOpportunityList(PagedSearchAssignDto search);

        /// <summary>
        /// 机会申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<SalesOpportunitiesDto>> ApplyOpportunityList(PagedSalesOpportunitiesDto search);

        /// <summary>
        /// 跟新客户的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回True,否则False</returns>
        Task UpdateOpportunitiesFollowUp(Guid id, DateTime contactNextTime, string contactLastContent);

        /// <summary>
        /// 线索转换
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> TransferClue(OpportunitiesTransferDto input, Guid userId);

        /// <summary>
        /// 线索转化为客户
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="userId">用户ID</param>
        Task<bool> TransformClue(Guid id, Guid userId);

        /// <summary>
        /// 获得分配给我的、待跟进的线索数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        Task<int> GetFollowClueCount(Guid userId);

    }
}
