/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：财务类的控制器
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200430
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.HttpApi.Finances.Admin
* │　类    名：FinanceController
* └──────────────────────────────────────────────────────────────┘
*/
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Finances;
using Umbrella.Crm.Models.Sales;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Finances.Admin
{
    /// <summary>
    /// 财务类的控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class FinanceController : UmbrellaCrmController
    {
        #region Fields
        private readonly IContractAppService _contractService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="contractService">合同</param>
        public FinanceController(IContractAppService contractService)
        {
            _contractService = contractService;
        }
        #endregion

        #region Methods

        #region 分页获取列表

        /// <summary>
        /// 分页获取列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ContractDto>>> GetAllContract([FromQuery]PagedContractDto input)
        {
            try
            {
                var result = await _contractService.GetPagedListAsync(input);
                return Result<PagedResultDto<ContractDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContractDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回合同信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ContractDto>> GetContract([FromQuery]Guid input)
        {
            try
            {
                var result = await _contractService.GetAsync(input);
                return Result<ContractDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ContractDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取待审核列表

        /// <summary>
        /// 获取待审核列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回待审核数据列表</returns>
        [HttpGet]
        [ActionName("get-paged-auditList")]
        public async Task<Result<PagedResultDto<ContractDto>>> GetAuditList([FromQuery]PagedContractDto input)
        {
            try
            {
                input.State = (int)AuditedStatusTypes.ToAudit;
                var result = await _contractService.GetPagedListAsync(input);
                return Result<PagedResultDto<ContractDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContractDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建合同

        /// <summary>
        /// 创建合同
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("create-contract")]
        public async Task<Result<Guid>> CreateContract([FromBody]CreateContractDto input)
        {
            try
            {
                var result = await _contractService.IsExist(input.ContractNumber);
                if (result)
                {
                    return Result<Guid>.Error(L[string.Empty]);
                }

                input.State = (int)AuditedStatusTypes.ToAudit;

                var contract = await _contractService.CreateAsync(input);
                return Result<Guid>.Success(contract);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">合同信息</param>
        /// <returns>更新后的数据</returns>
        [HttpPut]
        [ActionName("update-contract")]
        public async Task<Result<bool>> UpdateContract([FromBody]ContractDto input)
        {
            try
            {
                var model = await _contractService.GetAsync(input.Id);

                // 查询不到数据，或者数据状态是已经审核状态，不允许修改
                if (model == null || model.State == (int)AuditedStatusTypes.Normal || model.State == (int)AuditedStatusTypes.Audited)
                {
                    return Result<bool>.Error(L["UpdateFailed"]);
                }

                var result = await _contractService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 审核通过

        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="input">审核的数据</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpPut]
        [ActionName("audit-effective")]
        public async Task<Result<bool>> AuditEffective([FromBody]AuditOperateModel input)
        {
            try
            {
                var result = await _contractService.AuditContract(input.AuditId, input.Remarks, true);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 审核不通过

        /// <summary>
        /// 审核不通过
        /// </summary>
        /// <param name="input">审核的数据</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpPut]
        [ActionName("audit-invalid")]
        public async Task<Result<bool>> AuditInvalid([FromBody]AuditOperateModel input)
        {
            try
            {
                var result = await _contractService.AuditContract(input.AuditId, input.Remarks, false);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region  获取收款记录列表

        /// <summary>
        /// 获取收款记录列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-receiptsRecord-list")]
        public async Task<Result<PagedResultDto<ContractDto>>> GetListForReceiptsRecord([FromQuery]PagedContractDto input)
        {
            try
            {
                var result = await _contractService.GetPagedListAsync(input);
                return Result<PagedResultDto<ContractDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContractDto>>.Error(ex.Message);
            }     
        }
        #endregion

        #endregion
    }
}
