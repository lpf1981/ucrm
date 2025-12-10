using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Users.App;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/users/[controller]/[action]")]
    public class ServiceMessageController : UmbrellaController
    {
        #region Fileds
        private readonly IServiceMessageAppService _serviceMessageAppService;
        #endregion

        #region Constructor
        public ServiceMessageController(
             IServiceMessageAppService serviceMessageAppService)
        {
            _serviceMessageAppService = serviceMessageAppService;
        }
        #endregion

        #region Methods

        #region 发送客服消息

        /// <summary>
        /// 发送客服消息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("send")]
        public async Task<Result<Guid>> SendKefuMessage([FromBody] AppServiceMessageSendModel input)
        {
            ServiceMessageSendRequest request = new ServiceMessageSendRequest
            {

                SenderId = CurrentUser.Id.Value,
                SenderType = (int)UserTypes.Member,
                Content = input.Content,
                ContentType = input.ContentType,
            };

            var result = await _serviceMessageAppService.SendServiceMessage(request);
            return Result<Guid>.Success(result);
        }
        #endregion

        #region 更新客服消息已读状态

        /// <summary>
        /// 更新客服消息已读状态
        /// </summary>
        /// <param name="conversationId"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-read-status")]
        public async Task<Result<bool>> UpdateKefuMessageReadStatus([FromQuery] Guid conversationId)
        {
            var result = await _serviceMessageAppService.UpdateMessageReadStatus(conversationId, CurrentUser.Id.Value, (int)UserTypes.Member);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得客服消息分页

        /// <summary>
        /// 获得客服消息分页
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ServiceMessageDto>>> GetPagedListByUserAsync([FromQuery] AppSearchServiceMessageModel input)
        {
            AppPagedServiceMessageRequest page = new AppPagedServiceMessageRequest
            {
                UserId = input.UserId,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                MaxResultCount = input.PageSize,
            };
            var result = await _serviceMessageAppService.GetPagedListByUserAsync(page);
            return Result<PagedResultDto<ServiceMessageDto>>.Success(result);
        }
        #endregion

        #endregion
    }
}
