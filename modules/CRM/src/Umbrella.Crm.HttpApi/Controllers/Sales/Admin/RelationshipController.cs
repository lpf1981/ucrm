using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Sales;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    /// <summary>
    /// 关系映射控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class RelationshipController : UmbrellaCrmController
    {
        #region Fields
        // 销售机会
        private readonly IOpportunitiesRelationshipAppService _opportunitiesRelationshipAppService;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="opportunitiesRelationshipAppService">销售机会</param>
        /// <param name="developmentPlanService">开发计划</param>
        public RelationshipController(IOpportunitiesRelationshipAppService opportunitiesRelationshipAppService)
        {
            _opportunitiesRelationshipAppService = opportunitiesRelationshipAppService;
        }
        #endregion

        #region Method

        /// <summary>
        /// 创建用户和线索的映射
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回添加的数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateOpportunitiesRelationshipDto input)
        {
            try
            {
                var result = await _opportunitiesRelationshipAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] OpportunitiesRelationshipDto input)
        {
            try
            {
                var result = await _opportunitiesRelationshipAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 批量删除数据
        /// </summary>
        /// <param name="ids">要删除的数据ID集合</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("batch-delete-async")]
        public async Task<Result<bool>> DeleteManyAsync([FromBody] List<Guid> ids)
        {
            try
            {
                var result = await _opportunitiesRelationshipAppService.DeleteManyAsync(ids, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 删除自己的数据
        /// </summary>
        /// <param name="id">要删除的数据</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpDelete]
        [ActionName("delete-self")]
        public async Task<Result<bool>> DeleteSelf([FromBody] Guid id)
        {
            try
            {
                var result = await _opportunitiesRelationshipAppService.DeleteSelf(id, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 获取映射管理
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据列表</returns>
        [HttpGet]
        [ActionName("get-relationship-list")]
        public async Task<Result<List<OpportunitiesRelationshipDto>>> GetRelationshipList([FromQuery] int type, Guid id)
        {
            try
            {
                var result = await _opportunitiesRelationshipAppService.GetListAsync(type, id);
                return Result<List<OpportunitiesRelationshipDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<OpportunitiesRelationshipDto>>.Error(ex.Message);
            }
        }
        #endregion
    }
}
