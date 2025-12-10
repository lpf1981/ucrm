using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Finances;
using Umbrella.Crm.Models.Finances;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Finances.Admin
{
    /// <summary>
    /// 
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/receivable-plan/[action]")]
    public class ReceiptsPlansController : UmbrellaCrmController
    {
        #region Fields
        private readonly IReceiptsPlansAppService _receiptsPlansAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="receiptsPlansAppService">计划数据</param>
        public ReceiptsPlansController(IReceiptsPlansAppService receiptsPlansAppService)
        {
            _receiptsPlansAppService = receiptsPlansAppService;
        }
        #endregion

        #region Methods

        #region 
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateReceiptsPlansDto input)
        {
            try
            {
                var result = await _receiptsPlansAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }  
        }
        #endregion

        #region
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] ReceiptsPlansDto input)
        {
            try
            {
                var result = await _receiptsPlansAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _receiptsPlansAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ReceiptsPlansDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _receiptsPlansAppService.GetAsync(id);
                return Result<ReceiptsPlansDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ReceiptsPlansDto>.Error(ex.Message);
            }
        }
        #endregion

        #region
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ReceiptsPlansDto>>> GetPagedListAsync([FromQuery] PagedReceiptsPlansDto input)
        {
            try
            {
                var result = await _receiptsPlansAppService.GetPagedListAsync(input);
                return Result<PagedResultDto<ReceiptsPlansDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ReceiptsPlansDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region
        [HttpGet]
        [ActionName("page-by-customer")]
        public async Task<Result<PagedResultDto<ReceiptsPlansDto>>> GetPageByCustomer([FromQuery] PlanPageByCustomerModel input)
        {
            try
            {
                PagedReceiptsPlansDto page = new PagedReceiptsPlansDto
                {
                    CustomerId = input.CustomerId,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var result = await _receiptsPlansAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ReceiptsPlansDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ReceiptsPlansDto>>.Error(ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// 获得待回款提醒数量
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("remind-count")]
        public async Task<Result<int>> GetRemindCount()
        {
            try
            {
                var result = await _receiptsPlansAppService.GetRemindCount(CurrentUser.Id.Value);
                return Result<int>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex.Message);
            }
        }

        #endregion

    }
}
