using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Models.Users.Admin;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    public class BusinessCardController : UmbrellaController
    {
        #region Fileds
        private readonly IBusinessCardAppService _businessCardAppService;
        private readonly IBusinessCardSharedAppService _businessCardSharedAppService;
        #endregion

        #region Constructors
        public BusinessCardController(
             IBusinessCardAppService businessCardAppService,
             IBusinessCardSharedAppService businessCardSharedAppService)
        {
            _businessCardAppService = businessCardAppService;
            _businessCardSharedAppService = businessCardSharedAppService;
        }
        #endregion

        #region Methods

        #region 分页查询名片列表

        /// <summary>
        /// 分页查询用户
        /// </summary>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<BusinessCardDto>>> GetPagedListAsync([FromQuery] PagedBusinessCardDto input)
        {
            var list = await _businessCardAppService.GetPagedListAsync(input);

            return Result<PagedResultDto<BusinessCardDto>>.Success(list);
        }
        #endregion


        //#region 分页查询名片列表

        ///// <summary>
        ///// 分页查询用户
        ///// </summary>
        //[HttpGet]
        //[ActionName("GetPagedListAsync")]
        //public async Task<PagedResultDto<BusinessCardDto>> GetPagedListAsync([FromQuery] PagedBusinessCardDto input)
        //{
        //    var list = await _businessCardAppService.Statistics(input);

        //    return list;
        //}
        //#endregion

        #endregion
    }
}
