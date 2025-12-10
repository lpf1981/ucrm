/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：客户控制器
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200527
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.HttpApi.Customers.Admin
* │　类    名：CustomerController
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Models.Customers;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Customers.Admin
{
    /// <summary>
    /// 客户控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class CustomerController : UmbrellaCrmController
    {
        #region Fields
        private readonly ICustomersAppService _customersService;
        private readonly IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customersService">客户</param>
        public CustomerController(ICustomersAppService customersService, IUserInformationAppService userInformationAppService)
        {
            _customersService = customersService;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Methods

        #region 按条件获取列表

        /// <summary>
        /// 按条件获取列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<CustomerInfoDto>>> GetPagedListAsync([FromQuery] SearchCustomerModel input)
        {
            try
            {
                PagedCustomerInfoDto search = new PagedCustomerInfoDto
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    Keyword = input.Name,
                    IndustryId = input.IndustryId,
                    Level = input.Level,
                    Mobile = input.Mobile,
                    SceneType = input.SceneType,
                    Source = input.Source,
                };
                if (input.SceneType == 3)
                {
                    search.Ids = await _userInformationAppService.GetSubordinateId(CurrentUser.Id.Value);
                }
                var list = await _customersService.GetPagedListAsync(search);

                return Result<PagedResultDto<CustomerInfoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<CustomerInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取我的客户

        /// <summary>
        /// 获取我的客户
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("my-customer")]
        public async Task<Result<PagedResultDto<CustomerInfoDto>>> GetMyCustomer([FromQuery] PagedCustomerInfoDto query)
        {
            try
            {
                query.UserId = CurrentUser.Id.Value;
                var list = await _customersService.GetPagedListAsync(query);
                return Result<PagedResultDto<CustomerInfoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<CustomerInfoDto>>.Error(ex.Message);
            }
        }

        #endregion

        #region 创建客户

        /// <summary>
        /// 创建客户
        /// </summary>
        /// <param name="input">新建的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateCustomers([FromBody]CreateCustomerInfoDto input)
        {
            try
            {
                var tenantId = CurrentUser.TenantId.Value;
                if (!await _customersService.ValidateCustomerExceedOwnerLimit(tenantId, 1))
                {
                    return Result<Guid>.Error(string.Empty);
                }

                input.State = (int)CrmStatusTypes.Normal;
                var result = await _customersService.CreateAsync(input);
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
        /// 更新数据
        /// </summary>
        /// <param name="input">要修改的数据信息</param>
        /// <returns>返回修改的数据信息</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateCustomers([FromBody] CustomerInfoDto input)
        {
            try
            {
                var result = await _customersService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<CustomerInfoDto>> GetCustomer([FromQuery]Guid id)
        {
            try
            {
                var result = await _customersService.GetAsync(id);
                return Result<CustomerInfoDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<CustomerInfoDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除客户

        /// <summary>
        /// 删除客户
        /// </summary>
        /// <param name="userId">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteCustomer([FromQuery]Guid userId)
        {
            try
            {
                var result = await _customersService.DeleteAsync(userId);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 共享客户

        /// <summary>
        /// 共享客户
        /// </summary>
        /// <param name="input">客户信息</param>
        /// <returns>无返回值</returns>
        [HttpPost]
        [ActionName("shared-customer")]
        public async Task<Result<bool>> SharedCustomer([FromBody] SharedCustomerModel input)
        {
            try
            {
                await _customersService.SharedCustomer(input.Customer, input.User);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 转移客户

        /// <summary>
        /// 转移客户
        /// </summary>
        /// <param name="input">客户信息</param>
        /// <returns>无返回值</returns>
        [HttpPost]
        [ActionName("transfer-customer")]
        public async Task<Result<bool>> TransferCustomer([FromBody] SharedCustomerModel input)
        {
            try
            {
                await _customersService.TransferCustomer(input.Customer, input.UserId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 取消共享

        /// <summary>
        /// 取消共享
        /// </summary>
        /// <param name="input">客户信息</param>
        /// <returns>无返回值</returns>
        [HttpPost]
        [ActionName("unshared-customer")]
        public async Task<Result<bool>> UnSharedCustomer([FromBody] SharedCustomerModel input)
        {
            try
            {
                await _customersService.UnSharedCustomer(input.Customer);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除共享

        /// <summary>
        /// 删除共享
        /// </summary>
        /// <param name="input">客户信息</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-shared")]
        public async Task<Result<bool>> DeleteShared([FromBody]Guid input)
        {
            try
            {
                var result = await _customersService.DeleteAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 进入公海客户提醒的客户列表

        /// <summary>
        /// 进入公海客户提醒的客户列表
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("put-pool-remind-page")]
        public async Task<Result<PagedResultDto<CustomerInfoDto>>> GetPutPoolRemindCustomerPage([FromQuery] PagedCustomerInfoDto query)
        {
            try
            {
                var list = await _customersService.GetPutPoolRemindCustomerPage(query);

                return Result<PagedResultDto<CustomerInfoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<CustomerInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 进入公海客户的数量

        /// <summary>
        /// 进入公海客户的数量
        /// </summary>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("put-pool-remind-count")]
        public async Task<Result<int>> GetPutPoolRemindCustomerPage()
        {
            try
            {
                var result = await _customersService.GetPutPoolRemindCustomerCount();

                return Result<int>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得今日需联系客户数量

        /// <summary>
        /// 获得今日需联系客户数量
        /// </summary>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("today-contact-count")]
        public async Task<Result<int>> GetTodayContactCustomerCount()
        {
            try
            {
                var result = await _customersService.TodayContactCount(CurrentUser.Id.Value);
                return Result<int>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取用户简单信息

        /// <summary>
        /// 获取用户简单信息
        /// </summary>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("simple-list")]
        public async Task<Result<List<SimpleCustomerModel>>> GetSimpleList()
        {
            try
            {
                PagedCustomerInfoDto page = new PagedCustomerInfoDto
                {
                    MaxResultCount = 999,
                    SkipCount = 0,
                };
                var list = await _customersService.GetPagedListAsync(page);
                var result = list.Items.Select(customer => new SimpleCustomerModel
                {
                    Id = customer.Id,
                    Name = customer.CustomerName,
                }).ToList();

                return Result<List<SimpleCustomerModel>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<SimpleCustomerModel>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得分配给我的客户数量

        /// <summary>
        /// 获得分配给我的客户数量
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("follow-count")]
        public async Task<Result<int>> GetFollowCustomerCount()
        {
            try
            {
                var result = await _customersService.GetCountByFollow(CurrentUser.Id.Value);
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
