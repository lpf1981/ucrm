using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IServiceMessageAppService : IApplicationService
    {
        /// <summary>
        /// 发送客服消息
        /// </summary>
        /// <param name="input">信息</param>
        /// <returns>编号</returns>
        Task<Guid> SendServiceMessage(ServiceMessageSendRequest input);

        /// <summary>
        /// 【会员】发送客服消息
        /// </summary>
        /// <param name="input">信息</param>
        /// <returns>编号</returns>
        Task<Guid> AppSendServiceMessage(AppServiceMessageSendRequest input);

        /// <summary>
        /// 更新消息已读状态
        /// </summary>
        /// <param name="conversationId">会话编号</param>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">用户类型</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<bool> UpdateMessageReadStatus(Guid conversationId, Guid userId, int userType);

        /// <summary>
        /// 获得客服消息分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>客服消息分页</returns>
        Task<PagedResultDto<ServiceMessageDto>> GetPagedListAsync(PagedServiceMessageDto input);

        /// <summary>
        /// 【会员】获得客服消息分页
        /// </summary>
        /// <param name="input">请求</param>
        /// <returns>客服消息分页</returns>
        Task<PagedResultDto<ServiceMessageDto>> GetPagedListByUserAsync(AppPagedServiceMessageRequest input);
    }
}
