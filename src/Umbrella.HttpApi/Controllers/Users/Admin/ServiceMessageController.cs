using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Users.Admin;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    public class ServiceMessageController : UmbrellaController
    {
        #region Fileds
        private readonly IServiceMessageAppService _serviceMessageAppService;
        private readonly IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor
        public ServiceMessageController(
             IServiceMessageAppService serviceMessageAppService,
             IUserInformationAppService userInformationAppService)
        {
            _serviceMessageAppService = serviceMessageAppService;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Methods

        #region 发送客服消息

        /// <summary>
        /// 发送客服消息
        /// </summary>
        /// <param name="input">客服消息</param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("send")]
        [Authorize("promotion:kefu-message:send")]
        public async Task<Result<Guid>> SendMessage([FromBody] ServiceMessageSendRequest input)
        {
            input.SenderId = CurrentUser.Id.Value;
            input.SenderType = (int)UserTypes.Admin;
            var result = await _serviceMessageAppService.SendServiceMessage(input);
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
        [Authorize("promotion:kefu-message:update")]
        public async Task<Result<bool>> UpdateMessageReadStatus([FromBody] Guid conversationId)
        {
            var result = await _serviceMessageAppService.UpdateMessageReadStatus(conversationId, CurrentUser.Id.Value, (int)UserTypes.Admin);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得客服消息分页
        [HttpGet]
        [ActionName("get-paged-lsit")]
        [Authorize("promotion:kefu-message:query")]
        public async Task<Result<PagedResultDto<ServiceMessageDto>>> GetPagedListAsync([FromQuery] SearchServiceMessageRequest input)
        {
            PagedServiceMessageDto page = new PagedServiceMessageDto
            {
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                ConversationId = input.ConversationId,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                MaxResultCount = input.PageSize,
            };
            // 获得数据
            var result = await _serviceMessageAppService.GetPagedListAsync(page);

            // 拼接数据
            var userMap = await _userInformationAppService.GetListAsync(result.Items.Select(c => c.SenderId).ToList());
            foreach (var item in result.Items)
            {
                var user = userMap.FirstOrDefault(c => c.UserId == item.SenderId);
                if (user != null)
                {
                    item.SenderAvatar = user.Avatar;
                }
            }

            return Result<PagedResultDto<ServiceMessageDto>>.Success(result);
        }
        #endregion

        #endregion
    }
}
