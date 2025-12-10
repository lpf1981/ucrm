using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Models.Sales;
using Umbrella.Crm.Sales;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/business-status/[action]")]
    public class BusinessStatusController : UmbrellaCrmController
    {
        #region Fields
        private IBusinessStatusAppService _businessStatusAppService;
        private IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="salesOpportunitiesLogsAppService">跟进记录</param>
        /// <param name="developmentPlanService">开发计划</param>
        public BusinessStatusController(IBusinessStatusAppService businessStatusAppService, IUserInformationAppService userInformationAppService)
        {
            _businessStatusAppService = businessStatusAppService;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Methods

        #region 创建商机状态

        /// <summary>
        /// 创建商机状态
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回添加数据的ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] BusinessStatusModel input)
        {
            try
            {
                var result = await _businessStatusAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新商机状态

        /// <summary>
        /// 更新商机状态
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true，否则false</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] BusinessStatusModel input)
        {
            try
            {
                var result = await _businessStatusAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除商机状态

        /// <summary>
        /// 删除商机状态
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回True，否则False</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _businessStatusAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// 获得商机状态
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<BusinessStatusModel>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var entity = await _businessStatusAppService.GetBusinessStatusType(id);
                if (entity == null)
                {
                    return Result<BusinessStatusModel>.Error(L[""]);
                }
                var list = await _businessStatusAppService.GetBusinessStatusListByTypeId(id);

                var result= new BusinessStatusModel
                {
                    TypeId = entity.Id,
                    TypeName = entity.Name,
                    Statuses = list
                };

                return Result<BusinessStatusModel>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<BusinessStatusModel>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 获得商机状态分页
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<BusinessStatusTypeDto>>> GetPagedListAsync([FromQuery] PagedBusinessStatusTypeDto input)
        {
            try
            {
                var result = await _businessStatusAppService.GetPagedBusinessStatusTypeList(input);
                return Result<PagedResultDto<BusinessStatusTypeDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<BusinessStatusTypeDto>>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 获得商机状态列表
        /// </summary>
        /// <param name="typeId">数据ID</param>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("type-simple-list")]
        public async Task<Result<List<BusinessStatusTypeSimpleModel>>> GetStatusSimpleList([FromQuery] int typeId)
        {
            try
            {
                var list = await _businessStatusAppService.GetBusinessStatusTypeList();
                //// 过滤掉部门不匹配的
                //var deptId = (await _userInformationAppService.GetByUserId(CurrentUser.Id.Value))?.DeptId;
                //list.RemoveAll(c =>
                //    c.DeptIds != null &&
                //    c.DeptIds.Any() &&
                //    !c.DeptIds.Contains(deptId.Value)
                //);

                var result = list.Select(dto => new BusinessStatusTypeSimpleModel
                {
                    Id = dto.Id,
                    TypeName = dto.Name,
                    // 其他字段手动赋值
                }).ToList();

                return Result<List<BusinessStatusTypeSimpleModel>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<BusinessStatusTypeSimpleModel>>.Error(ex.Message);
            }
        }

        /// <summary>
        /// 获得商机状态列表
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("status-simple-list")]
        public async Task<Result<List<BusinessStatusDto>>> GetBusinessStatusSimpleList([FromQuery] Guid typeId)
        {
            try
            {
                var result = await _businessStatusAppService.GetBusinessStatusListByTypeId(typeId);
                return Result<List<BusinessStatusDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<BusinessStatusDto>>.Error(ex.Message);
            }
        }
        #endregion
    }
}
