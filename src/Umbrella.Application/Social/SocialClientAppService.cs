using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Umbrella.Enums;
using Umbrella.OAuth2;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Request;
using Umbrella.OAuth2.Utils;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Newtonsoft.Json;
using System.Net.Http;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Social
{
    public class SocialClientAppService : ApplicationService, ISocialClientAppService
    {
        #region Fields
        private readonly ISocialClientRepository _cocialClientRepository;
        private readonly IDistributedCache<IAuthRequest> _distributedCache;
        private readonly IAuthRequest authRequest;
        #endregion

        #region Constructor
        public SocialClientAppService(ISocialClientRepository cocialClientRepository)
        {
            _cocialClientRepository = cocialClientRepository;
        }
        #endregion

        #region Methods

        /****************微信公众号独有******************************/
        #region  微信公众号

        #region 创建签名

        /// <summary>
        /// 创建签名
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<string> CreateJsApiSignature(string appId, string appSecret)
        {
            // 获取 jsapi_ticket
            using (var client = new HttpClient())
            {
                var url = $"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={appId}&secret={appSecret}";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"获取 access_token 失败: {response.ReasonPhrase}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                if (result.errcode != null)
                {
                    throw new Exception($"获取 access_token 失败: {result.errmsg}");
                }

                return result.access_token; // 返回 access_token
            }
        }
        #endregion

        #endregion

        // =================== 微信小程序独有 ===================
        #region 微信小程序

        #region 获得微信小程序的手机信息

        /// <summary>
        /// 获得微信小程序的手机信息
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="phoneCode">手机授权码</param>
        /// <returns>手机信息</returns>
        public async Task<string> getWxMaPhoneNumberInfo(int userType, string phoneCode)
        {
            using (var client = new HttpClient())
            {
                string accessToken = "";
                // 微信接口地址
                var url = $"https://api.weixin.qq.com/wxa/business/getuserphonenumber?access_token={accessToken}";

                // 请求体
                var requestBody = new
                {
                    code = phoneCode
                };

                // 设置请求内容
                var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

                // 发送 POST 请求
                HttpResponseMessage response = await client.PostAsync(url, content);

                // 检查响应是否成功
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"获取手机号码失败: {response.StatusCode} - {response.ReasonPhrase}");
                }

                // 读取响应内容
                string jsonResponse = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                if (result.errcode != 0)
                {
                    throw new Exception($"获取手机号码失败: {result.errmsg}");
                }

                return result.phoneNumber; // 返回用户手机号码
            }
        }
        #endregion

        #region 获得小程序二维码

        /// <summary>
        /// 获得小程序二维码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<byte[]> GetWxaQrcode(SocialWxQrcodeRequest input)
        {
            try
            {
                var client = await _cocialClientRepository.GetAsync((int)SocialTypes.WECHAT_MINI_APP, (int)UserTypes.Member);
                var accessToken = await GetAccessTokenAsync(client.ClientId, client.ClientSecret);
                string url = $"https://api.weixin.qq.com/wxa/getwxacode";
                string refreshUrl = UrlBuilder.FromBaseUrl(url)
                    .QueryParam("access_token", accessToken).Build();

                var response = HttpUtils.RequestGet(url);

                return Encoding.UTF8.GetBytes(response);
            }
            catch (Exception e)
            {
                throw new Exception(L["SOCIAL_CLIENT_WEIXIN_MINI_APP_QRCODE_ERROR"]);
            }
        }
        #endregion

        #region 获取订阅模版

        /// <summary>
        /// 获取订阅模版
        /// </summary>
        /// <param name="userType"></param>
        /// <returns></returns>
        public async Task<List<WxTemplateInfo>> GetSubscribeTemplateList(int userType)
        {
            return new List<WxTemplateInfo>();
            var cocial = await _cocialClientRepository.GetAsync((int)SocialTypes.WECHAT_MINI_APP, (int)UserTypes.Member);
            var accessToken = await GetAccessTokenAsync(cocial.ClientId, cocial.ClientSecret);
            List<WxTemplateInfo> list = new List<WxTemplateInfo>();
            using (var client = new HttpClient())
            {
                var url = $"https://api.weixin.qq.com/cgi-bin/wxopen/template/list?access_token={accessToken}";
                var content = new StringContent("{\"offset\":0,\"count\":20}", System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"获取模板列表失败: {response.ReasonPhrase}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TemplateListResponse>(jsonResponse);

                if (result.errcode != 0)
                {
                    throw new Exception($"获取模板列表失败: {result.errmsg}");
                }

                return result.template_list; // 返回模板列表
            }
            return list;

        }
        #endregion

        #region 发送微信小程序订阅消息

        /// <summary>
        /// 发送微信小程序订阅消息
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="openId"></param>
        /// <param name="templateId"></param>
        public async Task SendSubscribeMessage(string accessToken, string openId, string templateId, string page, string formId, object data)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://api.weixin.qq.com/cgi-bin/message/subscribe/send?access_token={accessToken}";
                var requestBody = new
                {
                    touser = openId,
                    template_id = templateId,
                    page = page,
                    form_id = formId,
                    data = data
                };

                var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"发送订阅消息失败: {response.ReasonPhrase}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                if (result.errcode != 0)
                {
                    throw new Exception($"发送订阅消息失败: {result.errmsg}");
                }
            }
        }
        #endregion

        #region 获得社交平台的授权 URL

        /// <summary>
        /// 获得社交平台的授权 URL
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="redirectUri">重定向 URL</param>
        /// <returns>社交平台的授权 URL</returns>
        public async Task<string> GetAuthorizeUrl(int socialType, int userType, string redirectUri)
        {
            // 获得对应的 AuthRequest 实现
            var authRequest = await BuildAuthRequest(socialType, userType);
            // 生成跳转地址
            string authorizeUri = authRequest.Authorize();
            return ReplaceUrlQuery(authorizeUri, "redirect_uri", redirectUri);
        }
        #endregion

        #region 请求社交平台，获得授权的用户

        /// <summary>
        /// 请求社交平台，获得授权的用户
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">授权状态</param>
        /// <returns>授权的用户</returns>
        public async Task<object> GetAuthUser(int socialType, int userType, string code, string state)
        {
            // 构建请求
            var authRequest = await BuildAuthRequest(socialType, userType);
            AuthCallback authCallback = new AuthCallback() { Code = code, State = state };
            // 执行请求
            var authResponse = authRequest.Login(authCallback);
            if (!authResponse.Ok())
            {
                throw new Exception(string.Format(L["SOCIAL_USER_AUTH_FAILURE"], authResponse.Msg));
            }
            return (AuthUser)authResponse.Data;
        }
        #endregion

        #endregion

        #region 社交

        #region 创建社交客户端

        /// <summary>
        /// 创建社交客户端
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> CreateAsync(CreateSocialClientDto input)
        {
            // 校验重复
            var entity = await ValidateSocialClientUnique(null, input.UserType, input.SocialType);

            // 插入
            var client = ObjectMapper.Map(input, entity);
            var result = await _cocialClientRepository.InsertAsync(client);
            return result.Id;
        }
        #endregion

        #region 更新社交客户端

        /// <summary>
        /// 更新社交客户端
        /// </summary>
        /// <param name="updateReqVO"></param>
        public async Task<bool> UpdateAsync(SocialClientDto input)
        {
            // 校验存在
            await ValidateSocialClientExists(input.Id);
            // 校验重复
            var entity = await ValidateSocialClientUnique(input.Id, input.UserType, input.SocialType);

            // 更新
            var client = ObjectMapper.Map<SocialClientDto, SocialClient>(input, entity);
            var result = await _cocialClientRepository.UpdateAsync(client);
            return result != null;
        }
        #endregion

        #region 删除社交客户端

        /// <summary>
        /// 删除社交客户端
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            await ValidateSocialClientExists(id);
            // 删除
            await _cocialClientRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获取社交客户端

        /// <summary>
        /// 获取社交客户端
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public async Task<SocialClientDto> GetAsync(Guid id)
        {
            var result = await _cocialClientRepository.GetAsync(id);
            return ObjectMapper.Map<SocialClient, SocialClientDto>(result);
        }
        #endregion

        #region 分页获取社交客户端

        /// <summary>
        /// 分页获取社交客户端
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        public async Task<PagedResultDto<SocialClientDto>> GetPagedListAsync(PagedSocialClientDto input)
        {
            var result = await _cocialClientRepository.GetPagedListAsync(input.Name, input.SocialType, input.UserType, input.ClientId, input.Status, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<SocialClient>, List<SocialClientDto>>(result.Items);

            return new PagedResultDto<SocialClientDto>(result.TotalCount, list);
        }
        #endregion

        #endregion

        #endregion

        #region Utility

        #region
        public async Task<IAuthRequest> BuildAuthRequest(int socialType, int userType)
        {
            // 1. 先查找默认的配置项，从 application-*.yaml 中读取
            AuthRequestFactory authRequest = new AuthRequestFactory();
            string key = ((DefaultAuthSourceTypes)socialType).GetType().Name;
            var request = authRequest.getRequest(key);
            if (request == null)
            {
                throw new Exception(string.Format("社交平台(%d) 不存在", socialType));
            }
            // 2. 查询 DB 的配置项，如果存在则进行覆盖
            var client = await _cocialClientRepository.GetAsync(socialType, userType);
            if (client != null && client.Status == (int)CommonStatusTypes.Enable)
            {
                ClientConfig conf = new ClientConfig()
                {
                    ClientId = client.ClientId,
                    ClientSecret = client.ClientSecret,
                    AgentId = client.AgentId,
                    AlipayPublicKey = client.AlipayPublicKey,
                    RedirectUri = client.RedirectUri,
                    Scope = client.Scope,
                    StackOverflowKey = client.StackOverflowKey,
                    UnionId = client.UnionId,
                };
                // 2.3 设置会 request 里，进行后续使用
                authRequest.ClientConfigs.Add("config", conf);
            }
            return request;
        }
        #endregion

        private string ReplaceUrlQuery(string url, string key, string value)
        {
            var uriBuilder = new UriBuilder(url);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            // 移除现有的键（如果存在）  
            query.Remove(key);

            // 添加或替换键值对  
            query.Add(key, value);

            // 重建查询字符串并设置回UriBuilder  
            uriBuilder.Query = query.ToString();

            // 返回修改后的URL  
            return uriBuilder.ToString();
        }

        private async Task<IAuthRequest> GetWxMaService(int userType)
        {
            // 第一步，查询 DB 的配置项，获得对应的 WxMaService 对象
            var client = await _cocialClientRepository.GetAsync((int)SocialTypes.WECHAT_MINI_APP, userType);
            if (client != null && client.Status == 0)
            {
                var cachedData = await _distributedCache.GetAsync(client.ClientId + ":" + client.ClientSecret);
                return cachedData;
            }
            // 第二步，不存在 DB 配置项，则使用 application-*.yaml 对应的 WxMaService 对象
            return authRequest;
        }

        private async Task<string> GetAccessTokenAsync(string appId, string appSecret)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={appId}&secret={appSecret}";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"获取 access_token 失败: {response.ReasonPhrase}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                if (result.errcode != null)
                {
                    throw new Exception($"获取 access_token 失败: {result.errmsg}");
                }

                return result.access_token; // 返回 access_token
            }
        }

        private async Task<SocialClient?> ValidateSocialClientUnique(Guid? id, int userType, int socialType)
        {
            var client = await _cocialClientRepository.FirstOrDefaultAsync(c => c.SocialType == socialType && c.UserType == userType);
            if (client == null)
            {
                return client;
            }
            if (id == null || id != client.Id)
            { // 更新时，如果 id 不一致，说明重复
                throw new Exception(L["SOCIAL_CLIENT_UNIQUE"]);
            }
            return client;
        }

        private async Task ValidateSocialClientExists(Guid id)
        {
            if (!await _cocialClientRepository.AnyAsync(c => c.Id == id))
            {
                throw new Exception(L["OCIAL_CLIENT_NOT_EXISTS"]);
            }
        }
        #endregion
    }
}
