using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp.Application.Services;

namespace Umbrella.Application.Contracts.Users
{
    public interface IServiceConversationAppService : IApplicationService
    {
        /// <summary>
        /// 删除客服会话
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 客服会话置顶
        /// </summary>
        /// <param name="input">请求</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateConversationPinnedByAdmin(ConversationUpdatePinnedRequest input);

        /// <summary>
        /// 更新会话客服消息冗余信息
        /// </summary>
        /// <param name="input">消息</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateConversationLastMessage(ServiceMessageDto input);

        /// <summary>
        /// 将管理员未读消息计数更新为零
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAdminUnreadMessageCountToZero(Guid id);

        /// <summary>
        /// 更新会话对于管理员是否可见
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="adminDeleted">管理员是否可见</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateConversationAdminDeleted(Guid id, bool adminDeleted);

        /// <summary>
        /// 获得客服会话列表
        /// </summary>
        /// <returns>会话列表</returns>
        Task<List<ServiceConversationDto>> GetConversationList();

        /// <summary>
        /// 获得或创建会话
        /// 对于【会员】来说，有且仅有一个对话
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>客服会话</returns>
        Task<ServiceConversationDto> GetOrCreateConversation(Guid userId);

        /// <summary>
        /// 获得客服会话
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>客服会话</returns>
        Task<ServiceConversationDto> GetByUserIdAsync(Guid userId);

        /// <summary>
        /// 校验客服会话是否存在
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>客服会话</returns>
        Task<ServiceConversationDto>  GetAsync(Guid Id);

    }
}
