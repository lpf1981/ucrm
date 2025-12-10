using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Sales;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class DevelopmentPlanController : UmbrellaCrmController
    {
        #region Fields
        // 销售机会
        private readonly IDevelopmentPlanAppService _developmentPlanService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="salesOpportunitiesService">销售机会</param>
        /// <param name="developmentPlanService">开发计划</param>
        public DevelopmentPlanController(
            IDevelopmentPlanAppService developmentPlanService)
        {
            _developmentPlanService = developmentPlanService;
        }
        #endregion

        #region Method

        #region 计划

        #region 创建一个计划

        /// <summary>
        /// 创建一个计划
        /// </summary>
        /// <param name="input">创建的数据</param>
        /// <returns>返回添加的数据</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreatePlans([FromBody] CreateDevelopmentPlanDto input)
        {
            try
            {
                var result = await _developmentPlanService.CreateAsync(input);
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
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<DevelopmentPlanDto>>> GetPagedListAsync([FromQuery] PagedDevelopmentPlanDto input)
        {
            try
            {
                var result = await _developmentPlanService.GetPagedListAsync(input);
                return Result<PagedResultDto<DevelopmentPlanDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<DevelopmentPlanDto>>.Error(ex.Message);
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
        [ActionName("get-async")]
        public async Task<Result<DevelopmentPlanDto>> GetAsync([FromQuery] Guid input)
        {
            try
            {
                var result = await _developmentPlanService.GetAsync(input);
                return Result<DevelopmentPlanDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<DevelopmentPlanDto>.Error(ex.Message);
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
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] DevelopmentPlanDto input)
        {
            try
            {
                var result = await _developmentPlanService.UpdateAsync(input);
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
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeletePlans([FromQuery]Guid oppId)
        {
            try
            {
                var result = await _developmentPlanService.DeleteAsync(oppId);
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
