using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Social;
using Umbrella.Social;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Social.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/Social/[controller]/[action]")]
    public class SocialUserController : UmbrellaController
    {
        #region Fileds
        private readonly ISocialUserAppService _socialUserAppService;
        #endregion

        #region Constructor
        public SocialUserController(ISocialUserAppService socialUserAppService)
        {
            LocalizationResource = typeof(AccountResource);
            _socialUserAppService = socialUserAppService;
        }
        #endregion

        #region Methds

        #region 社交绑定，使用 code 授权码

        /// <summary>
        /// 社交绑定，使用 code 授权码
        /// </summary>
        /// <param name="Valid"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("bind-async")]
        public async Task<Result<bool>> socialBind([FromBody] SocialUserBindModel input)
        {
            var result = await _socialUserAppService.BindSocialUser(input);

            return Result<bool>.Success(!string.IsNullOrEmpty(result));
        }
        #endregion

        #region 取消社交绑定

        /// <summary>
        /// 取消社交绑定
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("unbind")]
        public async Task<Result<bool>> UnBindSocialUser([FromBody] SocialUserBindRequest input)
        {
            await _socialUserAppService.UnBindSocialUser(CurrentUser.Id.Value, (int)UserTypes.Admin, input.SocialType, input.OpenId);
            return Result<bool>.Success(true);
        }
        #endregion

        #region 获得绑定社交用户列表

        /// <summary>
        /// 获得绑定社交用户列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-bind-list")]
        public async Task<Result<List<SocialUserSimpleDto>>> GetListAsync()
        {
            var list = await _socialUserAppService.GetListAsync(CurrentUser.Id.Value, (int)UserTypes.Admin);
            // 转换为响应对象
            var result = list.Select(socialUser => new SocialUserSimpleDto
            {
                Id = socialUser.Id,
                Type = socialUser.Type,
                OpenId = socialUser.Openid,
                Nickname = socialUser.Nickname,
                Avatar = socialUser.Avatar // 这里修正了原 Java 误写成 nickname
            }).ToList();

            return Result< List < SocialUserSimpleDto >>.Success(result);
        }
        #endregion

        #region  获得社交用户

        /// <summary>
        /// 获得社交用户
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        //[Authorize("system:social-user:query")]
        public async Task<Result<SocialUserDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _socialUserAppService.GetAsync(id);
            return Result<SocialUserDto>.Success(result);
        }
        #endregion

        #region 获得社交用户分页

        /// <summary>
        /// 获得社交用户分页
        /// </summary>
        /// <param name="SocialUserPageReqVO"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        //[Authorize("system:social-user:query")]
        public async Task<Result<PagedResultDto<SocialUserDto>>> GetPagedListAsync([FromQuery] SearchSocialUserDto input)
        {
            PagedSocialUserDto page = new PagedSocialUserDto
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
            };

            var result = await _socialUserAppService.GetPagedListAsync(page);

            return Result<PagedResultDto<SocialUserDto>>.Success(result);
        }
        #endregion
        #endregion
    }
}
