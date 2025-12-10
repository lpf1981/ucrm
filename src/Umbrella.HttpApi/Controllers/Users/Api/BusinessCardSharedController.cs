using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp;

namespace Umbrella.Controllers.Users.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/ai/[controller]/[action]")]
    public class BusinessCardSharedController : UmbrellaController
    {
        #region Fileds
        protected IBusinessCardSharedAppService _businessCardSharedAppService { get; }
        #endregion

        #region Constructor
        public BusinessCardSharedController(
             IBusinessCardSharedAppService businessCardSharedAppService)
        {
            _businessCardSharedAppService = businessCardSharedAppService;
        }
        #endregion

        #region Methods

        #region 分享名片

        /// <summary>
        /// 分享名片
        /// </summary>
        /// <param name="createDto">参数类</param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("Shared")]
        //[AbpAuthorize(PermissionNames.AddClassify)]
        public async Task<Result<Guid>> Shared([FromBody] CreateBusinessCardSharedDto createDto)
        {
            var date = DateTime.Now.ToShortDateString();
            if (!CurrentUser.Id.HasValue)
            {
                throw new UserFriendlyException("");
            }
            createDto.Shareder = CurrentUser.Id.Value;
            var result = await _businessCardSharedAppService.CreateAsync(createDto);
            return Result<Guid>.Success(result);
        }
    #endregion

    #endregion
}
}
