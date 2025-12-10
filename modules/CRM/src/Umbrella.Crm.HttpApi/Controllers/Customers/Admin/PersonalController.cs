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
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Customers.Admin
{
    /// <summary>
    /// 个人信息
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class PersonalController : UmbrellaCrmController
    {
        #region Fields
        private readonly ICustomersAppService _customersService;
        private readonly IPhoneBookAppService _phoneBookService;
        private readonly IDailyLogsAppService _dailylogService;
        private readonly IWorkPlanAppService _workPlanService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customersService">客户</param>
        public PersonalController(ICustomersAppService customersService,
            IPhoneBookAppService phoneBookService,
            IDailyLogsAppService dailylogService,
            IWorkPlanAppService workPlanService
            )
        {
            _customersService = customersService;
            _phoneBookService = phoneBookService;
            _dailylogService = dailylogService;
            _workPlanService = workPlanService;
        }
        #endregion

        #region Methods

        #region PhoneBook

        #region 电话薄列表

        /// <summary>
        /// 电话薄列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-phonebook-list")]
        public async Task<Result<PagedResultDto<PhoneBookDto>>> PhoneBookList([FromQuery] PagedPhoneBookDto input)
        {
            try
            {
                var result = await _phoneBookService.GetPagedListAsync(input);
                return Result<PagedResultDto<PhoneBookDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<PhoneBookDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取电话簿详情

        /// <summary>
        /// 获取电话簿详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回电话簿详情</returns>
        [HttpGet]
        [ActionName("get-phoneBook-async")]
        public async Task<Result<PhoneBookDto>> GetPhoneBook([FromQuery] Guid input)
        {
            try
            {
                var result = await _phoneBookService.GetAsync(input);
                return Result<PhoneBookDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PhoneBookDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新电话簿

        /// <summary>
        /// 更新电话簿
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>返回更新的数据实体</returns>
        [HttpPut]
        [ActionName("update-phoneBook-async")]
        public async Task<Result<bool>> UpdatePhoneBook([FromBody] PhoneBookDto input)
        {
            try
            {
                var result = await _phoneBookService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除电话簿

        /// <summary>
        /// 删除电话簿
        /// </summary>
        /// <param name="phoneId">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-phoneBook-async")]
        public async Task<Result<bool>> DeletePhoneBook([FromQuery] Guid phoneId)
        {
            try
            {
                var result = await _phoneBookService.DeleteAsync(phoneId);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建一个电话簿

        /// <summary>
        /// 创建一个电话簿
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回添加的数据信息</returns>
        [HttpPost]
        [ActionName("create-phoneBook-async")]
        public async Task<Result<Guid>> CreatePhoneBook([FromBody] CreatePhoneBookDto input)
        {
            try
            {
                var userid = CurrentUser.Id.Value;
                input.BelongId = userid;
                var result = await _phoneBookService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #endregion

        #region Dailylog

        #region 工作日志列表

        /// <summary>
        /// 工作日志列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页结果</returns>
        [HttpGet]
        [ActionName("get-paged-dailylog-list")]
        public async Task<Result<PagedResultDto<DailyLogsDto>>> DailylogList([FromQuery] PagedDailyLogDto input)
        {
            try
            {
                var userid = CurrentUser.Id.Value;
                input.CreaterId = userid;
                var result = await _dailylogService.GetPagedListAsync(input);
                return Result<PagedResultDto<DailyLogsDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<DailyLogsDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 工作日志审核列表

        /// <summary>
        /// 工作日志审核列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页结果</returns>
        [HttpGet]
        [ActionName("get-paged-dailyAudited-list")]
        public async Task<Result<PagedResultDto<DailyLogsDto>>> DailyAuditedList([FromQuery] PagedDailyLogDto input)
        {
            try
            {
                var userid = CurrentUser.Id.Value;
                input.ReceiverId = userid;
                var result = await _dailylogService.GetPagedListAsync(input);
                return Result<PagedResultDto<DailyLogsDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<DailyLogsDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取工作日志详情

        /// <summary>
        /// 获取工作日志详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回工作日志详情</returns>
        [HttpGet]
        [ActionName("get-dailylog-async")]
        public async Task<Result<DailyLogsDto>> GetDailylog([FromQuery]Guid input)
        {
            try
            {
                var result = await _dailylogService.GetAsync(input);
                return Result<DailyLogsDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<DailyLogsDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新工作日志

        /// <summary>
        /// 更新工作日志
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的数据</returns>
        [HttpPut]
        [ActionName("update-dailylog-async")]
        public async Task<Result<bool>> UpdateDailylog([FromBody] DailyLogsDto input)
        {
            try
            {
                var model = await _dailylogService.GetAsync(input.Id);
                // 日志不允许非本人进行修改
                if (model == null || model.CreatorId != CurrentUser.Id.Value || model.IsDeleted)
                {
                    return Result<bool>.Error(L[string.Empty]);
                }

                var result = await _dailylogService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 工作日志审核

        /// <summary>
        /// 工作日志审核
        /// </summary>
        /// <param name="input">审核的数据信息</param>
        /// <returns>返回审核的日志信息</returns>
        [HttpPut]
        [ActionName("audit-dailyLog")]
        public async Task<Result<bool>> AuditDailyLog([FromBody] AuditDailyLogDto input)
        {
            try
            {
                input.ReceiverId = CurrentUser.Id.Value;
                input.RespondTime = DateTime.UtcNow;
                input.TenantId = CurrentUser.TenantId.Value;
                var result = await _dailylogService.AuditDailyLogsAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除工作日志

        /// <summary>
        /// 删除工作日志
        /// </summary>
        /// <param name="logId">日志ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-dailylog-async")]
        public async Task<Result<bool>> DeleteDailylog([FromQuery]Guid logId)
        {
            try
            {
                var result = await _dailylogService.DeleteAsync(logId);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建一个工作日志

        /// <summary>
        /// 创建一个工作日志
        /// </summary>
        /// <param name="input">添加的数据信息</param>
        /// <returns>返回添加的数据</returns>
        [HttpPost]
        [ActionName("create-dailylog-async")]
        public async Task<Result<Guid>> CreateDailylog([FromBody] CreateDailyLogsDto input)
        {
            try
            {
                var result = await _dailylogService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #endregion

        #region 计划

        #region 创建一个计划

        /// <summary>
        /// 创建一个计划
        /// </summary>
        /// <param name="input">创建的数据</param>
        /// <returns>返回添加的数据</returns>
        [HttpPost]
        [ActionName("create-plans-async")]
        public async Task<Result<Guid>> CreatePlans([FromBody] CreateWorkPlanDto input)
        {
            try
            {
                var result = await _workPlanService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 分页获取计划列表

        /// <summary>
        /// 分页获取计划列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-all-plans")]
        public async Task<Result<PagedResultDto<WorkPlanDto>>> GetAllPlans([FromQuery] PagedWorkPlanDto input)
        {
            try
            {
                var result = await _workPlanService.GetPagedListAsync(input);
                return Result<PagedResultDto<WorkPlanDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<WorkPlanDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取计划详情

        /// <summary>
        /// 获取计划详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回计划信息</returns>
        [HttpGet]
        [ActionName("get-plans-async")]
        public async Task<Result<WorkPlanDto>> GetPlans([FromQuery] Guid input)
        {
            try
            {
                var result = await _workPlanService.GetAsync(input);
                return Result<WorkPlanDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<WorkPlanDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新计划信息

        /// <summary>
        /// 更新计划信息
        /// </summary>
        /// <param name="input">要跟新的数据信息</param>
        /// <returns>返回更新后的信息</returns>
        [HttpPut]
        [ActionName("update-plans-async")]
        public async Task<Result<bool>> UpdatePlans([FromBody] WorkPlanDto input)
        {
            try
            {
                var result = await _workPlanService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除计划

        /// <summary>
        /// 要删除的数据ID
        /// </summary>
        /// <param name="oppId">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-plans-async")]
        public async Task<Result<bool>> DeletePlans([FromQuery] Guid oppId)
        {
            try
            {
               var result = await _workPlanService.DeleteAsync(oppId);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion
        #endregion

        #endregion
    }
}
