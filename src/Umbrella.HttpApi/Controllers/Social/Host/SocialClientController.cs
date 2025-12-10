using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Models.Social;
using Umbrella.Social;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Social.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/Social/[controller]/[action]")]
    public class SocialClientController : UmbrellaController
    {
        #region Fileds
        private readonly ISocialClientAppService _socialClientAppService;
        #endregion

        #region Constructor
        public SocialClientController(ISocialClientAppService socialClientAppService)
        {
            LocalizationResource = typeof(AccountResource);
            _socialClientAppService = socialClientAppService;
        }
        #endregion

        #region Methds

        #region 创建社交客户端

        /// <summary>
        /// 创建社交客户端
        /// </summary>
        /// <param name="RequestBody"></param>
        /// <param name="createReqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-async")]
        //[Authorize("system:social-client:create")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateSocialClientDto input)
        {
            var result = await _socialClientAppService.CreateAsync(input);

            return Result<Guid>.Success(result);
        }
        #endregion

        #region 更新社交客户端

        /// <summary>
        /// 更新社交客户端
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        //[Authorize("system:social-client:update")]
        public async Task<Result<bool>> UpdateAsync([FromBody] SocialClientDto input)
        {
            var result = await _socialClientAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除社交客户端

        /// <summary>
        /// 删除社交客户端
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        //[Authorize("system:social-client:delete")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _socialClientAppService.DeleteAsync(id);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得社交客户端

        /// <summary>
        /// 获得社交客户端
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        //[Authorize("system:social-client:query")]
        public async Task<Result<SocialClientDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _socialClientAppService.GetAsync(id);
            return Result<SocialClientDto>.Success(result);
        }
        #endregion

        #region  获得社交客户端分页
        /// <summary>
        /// 获得社交客户端分页
        /// </summary>
        /// <param name="SocialClientPageReqVO"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        //[Authorize("system:social-client:query")]
        public async Task<Result<PagedResultDto<SocialClientDto>>> GetPagedListAsync([FromQuery] PagedSocialClientDto input)
        {
            var result = await _socialClientAppService.GetPagedListAsync(input);

            return Result<PagedResultDto<SocialClientDto>>.Success(result);
        }
        #endregion

        #region 发送订阅消息

        [HttpPost]
        [ActionName("send-subscribe-message")]
        //[Authorize("system:social-client:query")]
        public async Task SendSubscribeMessage([FromBody] SocialWxaSubscribeMessageDto input)
        {
            await _socialClientAppService.SendSubscribeMessage(input.AccessToken, input.OpenId, input.TemplateId, input.Page, input.FormId, input.Data);
        }
        #endregion

        #endregion
    }
}
