using DeviceDetectorNET.Class.Device;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Host;
using Umbrella.Models.Users;
using Umbrella.Users;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    public class ApplyRecordController : UmbrellaController
    {
        #region Fileds
        protected IApplyRecordAppService _applyRecordAppService;
        private readonly IDataFilter _dataFilter;
        private readonly ICurrentUser _currentUser;
        #endregion

        #region Constructor
        public ApplyRecordController(
             IApplyRecordAppService applyRecordAppService,
             IDataFilter dataFilter,
             ICurrentUser currentUser)
        {
            LocalizationResource = typeof(AccountResource);

            _applyRecordAppService = applyRecordAppService;
            _dataFilter = dataFilter;
            _currentUser = currentUser;
        }
        #endregion

        #region Methods

        #region  分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ApplyRecordDto>>> GetPagedListAsync([FromQuery] SearchApplyRecordRequest input)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                PagedApplyRecordDto page = new PagedApplyRecordDto {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    Applyer = input.Applayer,
                    ApplyMobile = input.Mobile,
                    CompanyName = input.CompanyName,
                    StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                    EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                };
                var list = await _applyRecordAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ApplyRecordDto>>.Success(list);
            }
        }
        #endregion

        #region 删除数据

        /// <summary> 
        /// 删除数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromBody] Guid id)
        {
            var result =await _applyRecordAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取数据

        /// <summary> 
        /// 获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ApplyRecordDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _applyRecordAppService.GetAsync(id);

            return Result<ApplyRecordDto>.Success(result);
        }
        #endregion

        #region 审核数据

        /// <summary>
        /// 审核数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("audit-async")]
        public async Task<Result<bool>> AuditAsync([FromBody]AuditModel input)
        {
            var result = await _applyRecordAppService.AuditAsync(input.Id, input.AuditNote, input.State);
            return Result<bool>.Success(result);
        }
        #endregion

        #endregion
    }
}
