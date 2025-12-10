using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Application.Contracts.Users;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public class ServiceMessageAppService : ApplicationService, IServiceMessageAppService
    {
        #region Fields
        private readonly IServiceConversationAppService _serviceConversationAppService;
        private readonly IServiceMessageRepository _serviceMessageRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public ServiceMessageAppService(
            IServiceConversationAppService serviceConversationAppService)
        {
            _serviceConversationAppService = serviceConversationAppService;
        }

        #endregion

        #region Methods

        #region 发送客服消息

        /// <summary>
        /// 发送客服消息
        /// </summary>
        /// <param name="input">信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> SendServiceMessage(ServiceMessageSendRequest input)
        {
            // 1.1 校验会话是否存在
            var conversation = await _serviceConversationAppService.GetAsync(input.ConversationId);
            // 1.2 校验接收人是否存在
            ValidateReceiverExist(conversation.UserId, (int)UserTypes.Member);

            // 2.1 保存消息
            var message = new ServiceMessage
            {
                ConversationId = input.ConversationId,
                ContentType = input.ContentType,
                Content = input.Content,
                SenderId = input.SenderId,
                SenderType = input.SenderType,
                ReceiverId = conversation.UserId,
                ReceiverType = (int)UserTypes.Member,
            };
            var result = await _serviceMessageRepository.InsertAsync(message);
            // 2.2 更新会话消息冗余
            await _serviceConversationAppService.UpdateConversationLastMessage(ObjectMapper.Map<ServiceMessage, ServiceMessageDto>(result));

            // 3.1 发送消息给会员
            SendMessageToMemberAsync(conversation.UserId, "service_message_type", result);
            // 3.2 通知所有管理员更新对话
            SendMessageToAdminAsync("service_message_type", result);
            return result.Id;
        }
        #endregion

        #region 【会员】发送客服消息

        /// <summary>
        /// 【会员】发送客服消息
        /// </summary>
        /// <param name="input">信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> AppSendServiceMessage(AppServiceMessageSendRequest input)
        {
            // 1.1 设置会话编号
            ServiceMessage message = new ServiceMessage
            {
                Content = input.Content,
                ContentType = input.ContentType,
                SenderType = input.SenderType,
                SenderId = input.SenderId,
            };
            var conversation = await _serviceConversationAppService.GetOrCreateConversation(input.SenderId);
            message.ConversationId = conversation.Id;
            // 1.2 保存消息
            await _serviceMessageRepository.InsertAsync(message);

            // 2. 更新会话消息冗余
            await _serviceConversationAppService.UpdateConversationLastMessage(ObjectMapper.Map<ServiceMessage, ServiceMessageDto>(message));
            // 3. 通知所有管理员更新对话
            SendMessageToAdminAsync("service_message_type", message);
            return message.Id;
        }
        #endregion

        #region 更新消息已读状态

        /// <summary>
        /// 更新消息已读状态
        /// </summary>
        /// <param name="conversationId">会话编号</param>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">用户类型</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> UpdateMessageReadStatus(Guid conversationId, Guid userId, int userType)
        {
            // 1.1 校验会话是否存在
            var conversation = await _serviceConversationAppService.GetAsync(conversationId);
            // 1.2 如果是会员端处理已读，需要传递 userId；万一用户模拟一个 conversationId
            if ((int)UserTypes.Member == userType && conversation.UserId != userId)
            {
                throw new Exception(L["KEFU_CONVERSATION_NOT_EXISTS"]);
            }
            // 1.3 查询会话所有的未读消息 (tips: 多个客服，一个人点了，就都点了)
            var messageList = await _serviceMessageRepository.GetListAsync(conversationId, userType, false);
            if (messageList == null)
            {
                return false;
            }

            // 2.1 情况二：更新未读消息状态为已读
            await _serviceMessageRepository.UpdateReadStatusBatchByIds(messageList.Select(c => c.Id).ToList(), true);
            // 2.2 将管理员未读消息计数更新为零
            await _serviceConversationAppService.UpdateAdminUnreadMessageCountToZero(conversationId);

            // 2.3 发送消息通知会员，管理员已读 -> 会员更新发送的消息状态
            var message = messageList.FirstOrDefault(c => c.SenderType == (int)UserTypes.Member);

            if (message != null)
            {
                SendMessageToMemberAsync(message.SenderId, "service_message_read_status_change", null);
                // 2.4 通知所有管理员消息已读
                SendMessageToAdminAsync("service_message_read_status_change", null);
            }

            return true;
        }
        #endregion

        #region 获得客服消息分页

        /// <summary>
        /// 获得客服消息分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>客服消息分页</returns>
        public async Task<PagedResultDto<ServiceMessageDto>> GetPagedListAsync(PagedServiceMessageDto input)
        {
            var result = await _serviceMessageRepository.GetPagedListAsync(input.ConversationId, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<ServiceMessage>, List<ServiceMessageDto>>(result.Items);

            return new PagedResultDto<ServiceMessageDto>(result.TotalCount, list);
        }
        #endregion

        #region 【会员】获得客服消息分页

        /// <summary>
        /// 【会员】获得客服消息分页
        /// </summary>
        /// <param name="input">请求</param>
        /// <returns>客服消息分页</returns>
        public async Task<PagedResultDto<ServiceMessageDto>> GetPagedListByUserAsync(AppPagedServiceMessageRequest input)
        {
            // 1. 获得客服会话
            var conversation = await _serviceConversationAppService.GetByUserIdAsync(input.UserId);
            if (conversation == null)
            {
                return new PagedResultDto<ServiceMessageDto>();
            }
            // 2. 设置会话编号
            return await GetPagedListAsync(new PagedServiceMessageDto
            {
                ConversationId = conversation.Id,
                MaxResultCount = input.MaxResultCount,
                SkipCount = input.SkipCount
            });
        }
        #endregion

        #endregion

        #region Utility

        #region 校验数据

        /// <summary>
        /// 校验数据
        /// </summary>
        /// <param name="receiverId"></param>
        /// <param name="receiverType"></param>
        private void ValidateReceiverExist(Guid receiverId, int receiverType)
        {
            if ((int)UserTypes.Admin == receiverType)
            {
                //adminUserApi.validateUser(receiverId);
            }
            if ((int)UserTypes.Member == receiverType)
            {
                //memberUserApi.validateUser(receiverId);
            }
        }
        #endregion

        #region 发消息
        private void SendMessageToMemberAsync(Guid userId, string messageType, Object content)
        {
            //webSocketSenderApi.sendObject(UserTypeEnum.MEMBER.getValue(), userId, messageType, content);
        }
        #endregion

        #region
        private void SendMessageToAdminAsync(string messageType, Object content)
        {
            //webSocketSenderApi.sendObject(UserTypeEnum.ADMIN.getValue(), messageType, content);
        }
        #endregion

        #endregion
    }
}
