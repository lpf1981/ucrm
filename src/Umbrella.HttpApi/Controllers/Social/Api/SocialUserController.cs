using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Social;
using Umbrella.Social;

namespace Umbrella.Controllers.Social.Api
{

    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/users/[controller]/[action]")]
    public class SocialUserController : UmbrellaController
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
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("bind")]
        public async Task<Result<string>> SocialBind([FromBody] SocialUserBindRequest input)
        {
            string openid = await _socialUserAppService.BindSocialUser(new SocialUserBindModel
            {
                Code = input.Code,
                SocialType = input.SocialType,
                State = input.State,
                UserId = CurrentUser.Id.Value,
                UserType = (int)UserTypes.Member
            });
            return Result<string>.Success(openid);
        }
        #endregion

        #region 取消社交绑定

        /// <summary>
        /// 取消社交绑定
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("unbind")]
        public async Task<Result<bool>> SocialUnbind([FromBody] SocialUserUnbindRequest input)
        {
            await _socialUserAppService.UnBindSocialUser(CurrentUser.Id.Value, (int)UserTypes.Member, input.Type, input.Openid);
            return Result<bool>.Success(true);
        }
        #endregion

        #region 获得社交用户
        /// <summary>
        /// 获得社交用户
        /// </summary>
        /// <param name="type">类型</param>
        /// <returns>当前用户信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<SocialUserResponse>> GetAsync([FromQuery] int type)
        {
            var result = await _socialUserAppService.GetAsync((int)UserTypes.Member, CurrentUser.Id.Value, type);

            return Result<SocialUserResponse>.Success(result);
        }
        #endregion

        #region 获得微信小程序码(base64 image)

        /// <summary>
        /// 获得微信小程序码(base64 image)
        /// </summary>
        /// <param name="input"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("wxa-qrcode")]
        public async Task<Result<string>> GetWxaQrcode([FromBody] SocialWxQrcodeRequest input)
        {
            byte[] wxQrcode = await _socialClientAppService.GetWxaQrcode(input);
            var result = Encoding.UTF8.GetString(wxQrcode);
            return Result<string>.Success(result);
        }
        #endregion

        #region 获得微信小程订阅模板列表

        /// <summary>
        /// 获得微信小程订阅模板列表
        /// </summary>
        [HttpGet]
        [ActionName("get-subscribe-template-list")]
        public async Task<Result<List<WxTemplateInfo>>> GetSubscribeTemplateList()
        {
            var template = await _socialClientAppService.GetSubscribeTemplateList((int)UserTypes.Member);
            return Result<List<WxTemplateInfo>>.Success(template);
        }
        #endregion

        #endregion
    }
}
