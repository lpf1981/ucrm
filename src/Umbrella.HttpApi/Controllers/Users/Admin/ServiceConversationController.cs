using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Application.Contracts.Users;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    public class ServiceConversationController : UmbrellaController
    {
        #region Fileds
        private readonly IServiceConversationAppService _serviceConversationAppService;
        private readonly IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor
        public ServiceConversationController(
             IServiceConversationAppService serviceConversationAppService,
             IUserInformationAppService userInformationAppService)
        {
            _serviceConversationAppService = serviceConversationAppService;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Methods

        #region 置顶/取消置顶客服会话

        /// <summary>
        /// 置顶/取消置顶客服会话
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-conversation-pinned")]
        [Authorize("promotion:kefu-conversation:update")]
        public async Task<Result<bool>> UpdateConversationPinned([FromBody] ConversationUpdatePinnedRequest input)
        {
            var result = await _serviceConversationAppService.UpdateConversationPinnedByAdmin(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除客服会话

        /// <summary>
        /// 删除客服会话
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("deleteasync")]
        [Authorize("promotion:kefu-conversation:delete")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result= await _serviceConversationAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得客服会话列表

        /// <summary>
        /// 获得客服会话列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("list")]
        [Authorize("promotion:kefu-conversation:query")]
        public async Task<Result<List<ServiceConversationDto>>> GetListAsync()
        {
            // 查询会话列表
            var respList = await _serviceConversationAppService.GetConversationList();

            // 拼接数据
            var userMap = await _userInformationAppService.GetListAsync(respList.Select(c => c.UserId).ToList());

            foreach (var item in respList)
            {
                var user = userMap.Where(c=>c.UserId == item.UserId).FirstOrDefault();
                if(user!= null)
                {
                    item.UserAvatar = user.Avatar;
                    item.UserNickname = user.Nickname;
                }
            }
            return Result<List<ServiceConversationDto>>.Success(respList);
        }
        #endregion

        #endregion
    }
}
