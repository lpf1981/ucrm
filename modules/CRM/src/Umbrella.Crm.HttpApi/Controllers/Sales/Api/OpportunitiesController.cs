using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Models.Sales;
using Umbrella.Crm.Sales;
using Umbrella.Tools;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Api
{
    /// <summary>
    /// 机会控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Api")]
    [Route("api/crm/[controller]/[action]")]
    public class OpportunitiesController : UmbrellaCrmController
    {
        #region Fields
        // 销售机会
        private readonly ISalesOpportunitiesAppService _salesOpportunitiesService;
        private readonly IApplySalesOpportunitiesAppService _applySalesOpportunitiesAppService;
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
            IApplySalesOpportunitiesAppService applySalesOpportunitiesAppService,
            ICustomersAppService customersService)
        {
            _salesOpportunitiesService = salesOpportunitiesService;
            _applySalesOpportunitiesAppService = applySalesOpportunitiesAppService;
            _customersService = customersService;
        }
        #endregion

        #region Method

        #region 申请机会

        /// <summary>
        /// 申请机会
        /// </summary>
        /// <param name="input">选择的机会数据</param>
        /// <returns>无返回值</returns>
        [HttpPut]
        [ActionName("ApplyOpportunities")]
        public async Task<Result<bool>> ApplyOpportunities([FromBody] OpportunitySeletedModel input)
        {
            try
            {
                CreateApplySalesOpportunitiesDto dto = new CreateApplySalesOpportunitiesDto
                {
                    ApplyerID = CurrentUser.Id.Value,
                    ApplyReason = input.Remarks,
                    OpportunitiesId = input.OpportunityId[0],
                };

                var mode = await _applySalesOpportunitiesAppService.GetOpportunityByUser(dto.OpportunitiesId, dto.ApplyerID);
                if (mode != null)
                {
                    return Result<bool>.Error(L[string.Empty]);
                }

                await _applySalesOpportunitiesAppService.ApplyOpportunities(dto);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 被分配机会列表（个人）

        /// <summary>
        /// 被分配机会列表（个人）
        /// </summary>
        /// <param name="input">查询下参数</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("AssignOpportunityList")]
        public async Task<Result<PagedResultDto<SalesOpportunitiesDto>>> AssignOpportunityList([FromQuery] PagedSalesOpportunitiesDto input)
        {
            try
            {
                input.AssignorId = CurrentUser.Id.Value;
                var result = await _salesOpportunitiesService.GetPagedListAsync(input);
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<SalesOpportunitiesDto>>.Error(ex.Message);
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
        [ActionName("AcceptAssign")]
        public async Task<Result<CustomerInfoDto>> AcceptAssign([FromBody] AuditOperateModel input)
        {
            try
            {
                var opt = await _salesOpportunitiesService.GetAsync(input.AuditId);
                if (opt.OwnerUserId != CurrentUser.Id.Value || opt.State != (int)CrmStatusTypes.Assigned)
                {
                    return Result<CustomerInfoDto>.Error(L[string.Empty]); // 数据不是指派给当前用户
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
                return Result<CustomerInfoDto>.Success(result);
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
        /// <returns>操作成功返回True,否则False</returns>
        [HttpPost]
        [ActionName("RefuseAssign")]
        public async Task<Result<bool>> RefuseAssign([FromBody] AuditOperateModel input)
        {
            try
            {
                var opt = await _salesOpportunitiesService.GetAsync(input.AuditId);
                if (opt.OwnerUserId != CurrentUser.Id.Value || opt.State != (int)CrmStatusTypes.Assigned)
                {
                    return Result<bool>.Error(L[string.Empty]);// 数据不是指派给当前用户
                }

                var result = await _applySalesOpportunitiesAppService.RefuseAssign(input.AuditId, input.Remarks);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}
