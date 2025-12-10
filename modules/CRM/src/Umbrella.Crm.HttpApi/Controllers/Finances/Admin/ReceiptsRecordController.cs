using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Finances;
using Umbrella.Crm.Models.Finances;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Finances.Admin
{
    /// <summary>
    /// 回款控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/receivable/[action]")]
    public class ReceiptsRecordController : UmbrellaCrmController
    {
        #region Fields
        private readonly IReceiptsRecordAppService _receiptsRecordAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="receiptsRecordAppService">回款</param>
        public ReceiptsRecordController(IReceiptsRecordAppService receiptsRecordAppService)
        {
            _receiptsRecordAppService = receiptsRecordAppService;
        }
        #endregion

        #region Methods

        #region 创建回款

        /// <summary>
        /// 创建回款
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateReceiptsRecordDto input)
        {
            try
            {
                var result = await _receiptsRecordAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] ReceiptsRecordDto input)
        {
            try
            {
                var result= await _receiptsRecordAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除回款

        /// <summary>
        /// 删除回款
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromBody] Guid id)
        {
            try
            {
                var result = await _receiptsRecordAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得回款

        /// <summary>
        /// 获得回款
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ReceiptsRecordDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _receiptsRecordAppService.GetAsync(id);
                return Result<ReceiptsRecordDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ReceiptsRecordDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得回款分页

        /// <summary>
        /// 获得回款分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ReceiptsRecordResponse>>> GetPagedListAsync([FromQuery] ReceiptsRecordPageModel input)
        {
            try
            {
                PagedReceiptsRecordDto page = new PagedReceiptsRecordDto
                {
                    ContractId = input.ContractId,
                    CustomerId = input.CustomerId,
                    State = input.State,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var result = await _receiptsRecordAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ReceiptsRecordResponse>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ReceiptsRecordResponse>>.Error(ex.Message);
            }
        }
        #endregion

        #region 提交回款审批

        /// <summary>
        /// 提交回款审批
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPost]
        [ActionName("submit")]
        public async Task<Result<bool>> SubmitReceivable([FromQuery] Guid id)
        {
            try
            {
                var result = await _receiptsRecordAppService.SubmitReceivable(id, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得待审核回款数量

        /// <summary>
        /// 获得待审核回款数量
        /// </summary>
        /// <returns>返回数量</returns>
        [HttpGet]
        [ActionName("audit-count")]
        public async Task<Result<int>> GetAuditReceivableCount()
        {
            try
            {
                var result = await _receiptsRecordAppService.GetAuditCount(CurrentUser.Id.Value);
                return Result<int>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex.Message);
            }
        }
        #endregion

        #region 导出
        [HttpGet]
        [ActionName("export-excel")]
        public async Task<Result<IActionResult>> ExportToExcel([FromQuery] PagedReceiptsRecordDto input)
        {
            try
            {
                var list = await _receiptsRecordAppService.GetPagedListAsync(input);
                return Result<IActionResult>.Success(null);
            }
            catch (Exception ex)
            {
                return Result<IActionResult>.Error(ex.Message);
            }

            // 导出 Excel
        }
        #endregion

        #endregion
    }
}
