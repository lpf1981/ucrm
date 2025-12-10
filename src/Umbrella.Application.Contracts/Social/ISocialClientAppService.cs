using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Social
{
    public interface ISocialClientAppService : IApplicationService
    {
        /// <summary>
        /// 创建签名
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        Task<string> CreateJsApiSignature(string appId, string appSecret);

        /// <summary>
        /// 获得微信小程序的手机信息
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="phoneCode">手机授权码</param>
        /// <returns>手机信息</returns>
        Task<string> getWxMaPhoneNumberInfo(int userType, string phoneCode);

        /// <summary>
        /// 获得小程序二维码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<byte[]> GetWxaQrcode(SocialWxQrcodeRequest input);

        /// <summary>
        /// 获取订阅模版
        /// </summary>
        /// <param name="userType"></param>
        /// <returns></returns>
        Task<List<WxTemplateInfo>> GetSubscribeTemplateList(int userType);

        /// <summary>
        /// 发送微信小程序订阅消息
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="openId"></param>
        /// <param name="templateId"></param>
        Task SendSubscribeMessage(string accessToken, string openId, string templateId, string page, string formId, object data);


        /// <summary>
        /// 获得社交平台的授权 URL
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="redirectUri">重定向 URL</param>
        /// <returns>社交平台的授权 URL</returns>
        Task<string> GetAuthorizeUrl(int socialType, int userType, string redirectUri);

        /// <summary>
        /// 请求社交平台，获得授权的用户
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">授权状态</param>
        /// <returns>授权的用户</returns>
        Task<object> GetAuthUser(int socialType, int userType, string code, string state);

        /// <summary>
        /// 创建社交客户端
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        Task<Guid> CreateAsync(CreateSocialClientDto input);

        /// <summary>
        /// 更新社交客户端
        /// </summary>
        /// <param name="updateReqVO"></param>
        Task<bool> UpdateAsync(SocialClientDto input);

        Task<bool> DeleteAsync(Guid id);

        Task<SocialClientDto> GetAsync(Guid id);

        Task<PagedResultDto<SocialClientDto>> GetPagedListAsync(PagedSocialClientDto input);
    }
}
