using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Models.Sales;
using Umbrella.Crm.Sales;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    /// <summary>
    /// 商机业务控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class BusinessController : UmbrellaCrmController
    {
        #region Fields
        private readonly IBusinessAppService _businessAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="businessAppService">商机业务类</param>
        public BusinessController(IBusinessAppService businessAppService)
        {
            _businessAppService = businessAppService;
        }
        #endregion

        #region Methods

        #region 创建商机

        /// <summary>
        /// 创建商机
        /// </summary>
        /// <param name="input">要创建的数据</param>
        /// <returns>返回数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateBusinessDto input)
        {
            try
            {
                var result = await _businessAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新商机

        /// <summary>
        /// 更新商机
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] BusinessDto input)
        {
            try
            {
                var result = await _businessAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除商机

        /// <summary>
        /// 删除商机
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _businessAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得商机

        /// <summary>
        /// 获得商机
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<BusinessDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var business = await _businessAppService.GetAsync(id);
                return Result<BusinessDto>.Success(business);
            }
            catch (Exception ex)
            {
                return Result<BusinessDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人的精简列表

        /// <summary>
        /// 获得联系人的精简列表
        /// </summary>
        /// <returns>返回列表</returns>
        [HttpGet]
        [ActionName("simple-all-list")]
        public async Task<Result<List<BusinessSimpleVO>>> GetSimpleListAsync()
        {
            try
            {
                var list = await _businessAppService.GetSimpleListAsync(CurrentUser.Id.Value);
                return Result<List<BusinessSimpleVO>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<BusinessSimpleVO>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得商机分页

        /// <summary>
        /// 获得商机分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页结果</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<BusinessDto>>> GetPagedListAsync([FromQuery] SearchBusinessModel input)
        {
            try
            {
                PagedBusinessDto page = new PagedBusinessDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    SceneType = input.SceneType,
                    Name = input.Name,
                    UserId = CurrentUser.Id,
                };
                var pageResult = await _businessAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<BusinessDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<BusinessDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得商机分页，基于指定客户

        /// <summary>
        /// 获得商机分页，基于指定客户
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回查询结果</returns>
        [HttpGet]
        [ActionName("page-by-customer")]
        public async Task<Result<PagedResultDto<BusinessDto>>> GetPageByCustomerAsync([FromBody] SearchCustomerModel input)
        {
            try
            {
                if (!input.CustomerId.HasValue)
                {
                    return Result<PagedResultDto<BusinessDto>>.Error(L["CUSTOMER_NOT_EXISTS"]);
                }

                PagedBusinessDto search = new PagedBusinessDto
                {
                    CustomerId = input.CustomerId,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _businessAppService.GetPagedListAsync(search);
                return Result<PagedResultDto<BusinessDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<BusinessDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人的商机分页

        /// <summary>
        /// 获得联系人的商机分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页结果</returns>
        [HttpGet]
        [ActionName("page-by-contact")]
        public async Task<Result<PagedResultDto<BusinessDto>>> GetPageByContactAsync([FromBody] SearchContactModel input)
        {
            try
            {
                PagedBusinessDto search = new PagedBusinessDto
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _businessAppService.GetPagedListAsync(search);
                return Result<PagedResultDto<BusinessDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<BusinessDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 商机转移

        /// <summary>
        /// 商机转移
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true，否则-false</returns>
        [HttpGet]
        [ActionName("transfer")]
        public async Task<Result<bool>> TransferBusiness([FromBody] BusinessTransferDto input)
        {
            try
            {
                var result = await _businessAppService.TransferBusiness(input, CurrentUser.Id.Value);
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
