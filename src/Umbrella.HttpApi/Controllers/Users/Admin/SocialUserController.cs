using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Social;
using Umbrella.Models.Users.Admin;
using Umbrella.Social;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Admin
{
    /// <summary>
    /// 用户 App - 社交用户
    /// </summary>
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    public class SocialUserController : AppApiControllerBase
    {
        #region Fileds
        private readonly ISocialUserAppService _socialUserAppService;
        private readonly ISocialClientAppService _socialClientAppService;
        #endregion

        #region Constructor
        public SocialUserController(
             ISocialUserAppService socialUserAppService,
             ISocialClientAppService socialClientAppService)
        {
            _socialUserAppService = socialUserAppService;
            _socialClientAppService = socialClientAppService;
        }
        #endregion

        #region Methods

        #region 社交绑定，使用 code 授权码

        /// <summary>
        /// 社交绑定，使用 code 授权码
        /// </summary>
        /// <param name="input">绑定数据</param>
        /// <returns>返回openid</returns>
        [HttpPost]
        [ActionName("bind")]
        public async Task<Result<string>> SocialBind([FromBody] SocialBindRequest input)
        {
            var openid = await _socialUserAppService.BindSocialUser(new SocialUserBindModel
            {
                Code = input.Code,
                SocialType = input.SocialType,
                State = input.State.ToString(),
                UserId = CurrentUser.Id.Value,
                UserType = (int)UserTypes.Member,
            });

            return Result<string>.Success(openid);
        }
        #endregion

        #region 取消社交绑定

        /// <summary>
        /// 取消社交绑定
        /// </summary>
        /// <param name="input">删除数据</param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("unbind")]
        [Authorize]
        public async Task<Result<bool>> SocialUnbind([FromBody] SocialUserUnbindRequest input)
        {
           var result =  await _socialUserAppService.UnBindSocialUser(CurrentUser.Id.Value, (int)UserTypes.Member, input.Type, input.Openid);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得社交用户

        /// <summary>
        /// 获得社交用户
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<SocialUserResponse>> GetAsync([FromQuery] int type)
        {
            var socialUser = await _socialUserAppService.GetAsync((int)UserTypes.Member, CurrentUser.Id.Value, type);
            return Result<SocialUserResponse>.Success(socialUser);
        }
        #endregion

        #region 获得微信小程序码(base64 image)
        /// <summary>
        /// 获得微信小程序码(base64 image)
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("wxa-qrcode")]
        public async Task<Result<string>> GetWxaQrcode([FromBody] SocialWxQrcodeRequest input)
        {
            byte[] wxQrcode = await _socialClientAppService.GetWxaQrcode(input);

            return Result<string>.Success(Encoding.UTF8.GetString(wxQrcode));
        }
        #endregion

        #region 获得微信小程订阅模板列表

        /// <summary>
        /// 获得微信小程订阅模板列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-subscribe-template-list")]
        public async Task<Result<List<WxTemplateInfo>>> GetSubscribeTemplateList()
        {
            var template = await _socialClientAppService.GetSubscribeTemplateList((int)UserTypes.Member);

            return Result<List<WxTemplateInfo>>.Success(template);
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
        public async Task<Result<PagedResultDto<SocialUserDto>>> GetPagedListAsync([FromQuery] SearchSocialUserModel input)
        {
            PagedSocialUserDto page = new PagedSocialUserDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                Nickname = input.Nickname,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                Openid = input.Openid,
                Type = input.Type,
            };
            var pageResult = await _socialUserAppService.GetPagedListAsync(page);

            return Result<PagedResultDto<SocialUserDto>>.Success(pageResult);
        }
        #endregion

        #endregion
    }
}
