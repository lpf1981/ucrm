using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Models.Sales;
using Umbrella.Crm.Sales;
using Umbrella.Tools;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    /// <summary>
    /// 机会控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/clue/[action]")]
    public class OpportunitiesController : UmbrellaCrmController
    {
        #region Fields
        // 销售机会
        private readonly ISalesOpportunitiesAppService _salesOpportunitiesService;
        private readonly IApplySalesOpportunitiesAppService _applySalesOpportunitiesService;
        private readonly ICustomersAppService _customersService;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="salesOpportunitiesService">销售机会</param>
        /// <param name="developmentPlanService">开发计划</param>
        public OpportunitiesController(
            ISalesOpportunitiesAppService salesOpportunitiesService,
            IApplySalesOpportunitiesAppService applySalesOpportunitiesService,
            ICustomersAppService customersService)
        {
            _salesOpportunitiesService = salesOpportunitiesService;
            _applySalesOpportunitiesService = applySalesOpportunitiesService;
            _customersService = customersService;
        }
        #endregion

        #region Method

        #region 创建一个机会信息

        /// <summary>
        /// 创建一个机会信息
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加的信息</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateSalesOpportunitiesDto input)
        {
            try
            {
                var result = await _salesOpportunitiesService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 分页获取机会列表

        /// <summary>
        /// 分页获取机会列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<SalesOpportunitiesDto>>> GetAllOpportunities([FromQuery] SearchSalesOpportunitiesModel input)
        {
            try
            {
                PagedSalesOpportunitiesDto page = new PagedSalesOpportunitiesDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    AssignorId = input.AssignorId,
                    Keyword = input.Name,
                };
                var result = await _salesOpportunitiesService.GetPagedListAsync(page);
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取机会详情

        /// <summary>
        /// 获取机会详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<SalesOpportunitiesDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _salesOpportunitiesService.GetAsync(id);
                return Result<SalesOpportunitiesDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<SalesOpportunitiesDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新机会信息

        /// <summary>
        /// 更新机会信息
        /// </summary>
        /// <param name="input">要修改的数据信息</param>
        /// <returns>返回修改的数据信息</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateOpportunities([FromBody] SalesOpportunitiesDto input)
        {
            try
            {
                var result = await _salesOpportunitiesService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除机会

        /// <summary>
        /// 删除机会
        /// </summary>
        /// <param name="oppId">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteOpportunities([FromQuery] Guid id)
        {
            try
            {
                var result = await _salesOpportunitiesService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region  分配机会

        /// <summary>
        /// 分配机会
        /// </summary>
        /// <param name="input">选择的机会数据</param>
        /// <returns>无返回值</returns>
        [HttpPut]
        [ActionName("assign-opportunities")]
        public async Task<Result<bool>> AssignOpportunities([FromBody] OpportunitySeletedModel input)
        {
            try
            {
                await _applySalesOpportunitiesService.AssignSaleOpportunity(input.ReceiverId, input.OpportunityId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 审核机会

        /// <summary>
        /// 审核机会
        /// </summary>
        /// <param name="input">选择的机会数据</param>
        /// <returns>审核通过返回True,否则False,</returns>
        [HttpPut]
        [ActionName("audit-opportunities")]
        public async Task<Result<bool>> AuditApplyOpportunities([FromBody] OpportunitySeletedModel input)
        {
            try
            {
                var result = await _applySalesOpportunitiesService.AuditApply(input.ReceiveDataId, input.ReceiverId);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 申请机会列表

        /// <summary>
        /// 申请机会列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("apply-opportunity-list")]
        public async Task<Result<PagedResultDto<SalesOpportunitiesDto>>> ApplyOpportunityList([FromQuery] PagedSalesOpportunitiesDto input)
        {
            try
            {
                var result = await _salesOpportunitiesService.ApplyOpportunityList(input);

                return Result<PagedResultDto<SalesOpportunitiesDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 被分配机会列表（个人）

        /// <summary>
        /// 被分配机会列表（个人）
        /// </summary>
        /// <param name="input">查询下inxi</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("assign-opportunity-list")]
        public async Task<Result<PagedResultDto<SalesOpportunitiesDto>>> AssignOpportunityList([FromQuery] PagedSearchAssignDto input)
        {
            try
            {
                input.AssignorId = CurrentUser.Id.Value;
                var result = await _salesOpportunitiesService.AssignOpportunityList(input);
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 申请人列表

        /// <summary>
        /// 申请人列表
        /// </summary>
        /// <param name="input">分页信息</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("apply-user-list")]
        public async Task<Result<PagedResultDto<ApplySalesOpportunitiesDto>>> ApplyUserList([FromQuery] PagedApplySalesOpportunitiesDto input)
        {
            try
            {
                var result = await _applySalesOpportunitiesService.GetPagedListAsync(input);

                return Result<PagedResultDto<ApplySalesOpportunitiesDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ApplySalesOpportunitiesDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 接受指定的分配

        /// <summary>
        /// 接受指定的分配
        /// </summary>
        /// <param name="input">审核的数据</param>
        /// <returns>返回分配的用户信息</returns>
        [HttpPost]
        [ActionName("accept-assign")]
        public async Task<Result<CustomerInfoDto>> AcceptAssign([FromBody] AuditOperateModel input)
        {
            try
            {
                var opt = await _salesOpportunitiesService.GetAsync(input.AuditId);
                if (opt.OwnerUserId != CurrentUser.Id.Value || opt.State != (int)CrmStatusTypes.Assigned)
                {
                    return Result<CustomerInfoDto>.Error(L[string.Empty]);
                }

                CreateCustomerInfoDto dto = new CreateCustomerInfoDto
                {
                    CustomerName = opt.CustomerName,
                    CustomerSN = CommonHelper.ProductSerialNumber(),
                    Mobile = opt.Telephone,
                    OwnerUserId = opt.OwnerUserId,
                    Contacts = opt.Contacts,
                    Grade = opt.Grade,
                    Source = opt.SaleSource,
                };
                var result = await _customersService.GenerateCustomer(dto, input.AuditId);

                return Result<CustomerInfoDto>.Success(result); ;
            }
            catch (Exception ex)
            {
                return Result<CustomerInfoDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 拒绝指定的分配

        /// <summary>
        /// 拒绝指定的分配
        /// </summary>
        /// <param name="input">审核的数据</param>
        /// <returns>操作成功返回true,否则false</returns>
        [HttpPost]
        [ActionName("refuse-assign")]
        public async Task<Result<bool>> RefuseAssign([FromBody] AuditOperateModel input)
        {
            try
            {
                var opt = await _salesOpportunitiesService.GetAsync(input.AuditId);
                if (opt.OwnerUserId != CurrentUser.Id.Value || opt.State != (int)CrmStatusTypes.Assigned)
                {
                    return Result<bool>.Error(L[""]);
                }

                var result = await _applySalesOpportunitiesService.RefuseAssign(input.AuditId, input.Remarks);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 线索转移

        /// <summary>
        /// 线索转移
        /// </summary>
        /// <param name="input">转移的数据</param>
        /// <returns>转移成功过返回-true,否则-false</returns>
        [HttpPost]
        [ActionName("transfer")]
        public async Task<Result<bool>> TransferClue([FromBody] OpportunitiesTransferDto input)
        {
            try
            {
                var result = await _salesOpportunitiesService.TransferClue(input, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 线索转化为客户

        /// <summary>
        /// 线索转化为客户
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpPost]
        [ActionName("transform")]
        public async Task<Result<bool>> TransformClue([FromBody] Guid id)
        {
            try
            {
                var result = await _salesOpportunitiesService.TransformClue(id, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得分配给我的、待跟进的线索数量
        /// <summary>
        /// 获得分配给我的、待跟进的线索数量
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("follow-count")]
        public async Task<Result<int>> GetFollowClueCount()
        {
            try
            {
                var result = await _salesOpportunitiesService.GetFollowClueCount(CurrentUser.Id.Value);
                return Result<int>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex.Message);
            }
        }
        #endregion

        #endregion

    }
}
