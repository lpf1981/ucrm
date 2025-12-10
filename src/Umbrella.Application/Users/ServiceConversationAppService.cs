using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Application.Contracts.Users;
using Umbrella.Enums;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public class ServiceConversationAppService : ApplicationService, IServiceConversationAppService
    {
        #region Fields
        private readonly IServiceConversationRepository _serviceConversationRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public ServiceConversationAppService(
            IServiceConversationRepository serviceConversationRepository)
        {
            _serviceConversationRepository = serviceConversationRepository;
        }

        #endregion

        #region Methods

        #region 删除客服会话

        /// <summary>
        /// 删除客服会话
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            var modle = await ValidateKefuConversationExists(id);

            // 只有管理员端可以删除会话，也不真的删，只是管理员端看不到啦
            modle.AdminDeleted = true;
            var reuslt = await _serviceConversationRepository.UpdateAsync(modle);

            return reuslt != null;
        }
        #endregion

        #region 客服会话置顶

        /// <summary>
        /// 客服会话置顶
        /// </summary>
        /// <param name="input">请求</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateConversationPinnedByAdmin(ConversationUpdatePinnedRequest input)
        {
            // 校验存在
            var modle = await ValidateKefuConversationExists(input.Id);

            modle.AdminPinned = input.AdminPinned;
            // 更新管理员会话置顶状态
            var reuslt = await _serviceConversationRepository.UpdateAsync(modle);

            return reuslt != null;
        }
        #endregion

        #region 更新会话客服消息冗余信息

        /// <summary>
        /// 更新会话客服消息冗余信息
        /// </summary>
        /// <param name="input">消息</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateConversationLastMessage(ServiceMessageDto input)
        {
            // 1.1 校验会话是否存在
            var conversation = await ValidateKefuConversationExists(input.ConversationId);
            // 1.2 更新会话消息冗余
            conversation.LastMessageTime = input.CreationTime;
            conversation.LastMessageContent = input.Content;
            conversation.LastMessageContentType = input.ContentType;
            await _serviceConversationRepository.UpdateAsync(conversation);

            // 2.1 更新管理员未读消息数
            if ((int)UserTypes.Member == input.SenderType)
            {
                await _serviceConversationRepository.UpdateAdminUnreadMessageCountIncrement(input.ConversationId);
            }
            // 2.2 会员用户发送消息时，如果管理员删除过会话则进行恢复
            if (conversation.AdminDeleted)
            {
                await UpdateConversationAdminDeleted(input.ConversationId, false);
            }

            return true;
        }
        #endregion

        #region 将管理员未读消息计数更新为零

        /// <summary>
        /// 将管理员未读消息计数更新为零
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateAdminUnreadMessageCountToZero(Guid id)
        {
            // 校验存在
            var model = await ValidateKefuConversationExists(id);
            model.adminUnreadMessageCount = 0;
            var result = await _serviceConversationRepository.UpdateAsync(model);
            // 管理员未读消息数归零
            return result != null;
        }
        #endregion

        #region 更新会话对于管理员是否可见

        /// <summary>
        /// 更新会话对于管理员是否可见
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="adminDeleted">管理员是否可见</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateConversationAdminDeleted(Guid id, bool adminDeleted)
        {
            var model = await ValidateKefuConversationExists(id);

            model.AdminDeleted = adminDeleted;
            var result = await _serviceConversationRepository.UpdateAsync(model);
            return result != null;
        }
        #endregion

        #region 获得客服会话列表

        /// <summary>
        /// 获得客服会话列表
        /// </summary>
        /// <returns>会话列表</returns>
        public async Task<List<ServiceConversationDto>> GetConversationList()
        {
            var result = await _serviceConversationRepository.GetConversationList();

            return ObjectMapper.Map<List<ServiceConversation>, List<ServiceConversationDto>>(result);
        }
        #endregion

        #region 获得或创建会话

        /// <summary>
        /// 获得或创建会话
        /// 对于【会员】来说，有且仅有一个对话
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>客服会话</returns>
        public async Task<ServiceConversationDto> GetOrCreateConversation(Guid userId)
        {
            var conversation = await _serviceConversationRepository.GetAsync(c => c.UserId == userId);
            // 没有历史会话，则初始化一个新会话
            if (conversation == null)
            {
                conversation = new ServiceConversation()
                {
                    UserId = userId,
                    LastMessageTime = DateTime.Now,
                    LastMessageContent = string.Empty,
                    LastMessageContentType = (int)ServiceMessageContentTypes.TEXT,
                    AdminPinned = false,
                    userDeleted = false,
                    AdminDeleted = false,
                    adminUnreadMessageCount = 0,
                };
                await _serviceConversationRepository.InsertAsync(conversation);
            }
            return ObjectMapper.Map<ServiceConversation, ServiceConversationDto>(conversation);
        }
        #endregion

        #region 获得客服会话

        /// <summary>
        /// 获得客服会话
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>客服会话</returns>
        public async Task<ServiceConversationDto> GetByUserIdAsync(Guid userId)
        {
            var result = await _serviceConversationRepository.GetAsync(c => c.UserId == userId);

            return ObjectMapper.Map<ServiceConversation, ServiceConversationDto>(result);
        }
        #endregion

        #region 校验客服会话是否存在

        /// <summary>
        /// 校验客服会话是否存在
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>客服会话</returns>
        public async Task<ServiceConversationDto> GetAsync(Guid id)
        {
            var conversation = await _serviceConversationRepository.GetAsync(id);
            if (conversation == null)
            {
                throw new Exception(L["KEFU_CONVERSATION_NOT_EXISTS"]);
            }
            return ObjectMapper.Map<ServiceConversation, ServiceConversationDto>(conversation);
        }
        #endregion

        #endregion

        #region Utility

        /// <summary>
        /// 校验客服会话是否存在
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>客服会话</returns>
        private async Task<ServiceConversation> ValidateKefuConversationExists(Guid id)
        {
            var conversation = await _serviceConversationRepository.GetAsync(id);
            if (conversation == null)
            {
                throw new Exception(L["KEFU_CONVERSATION_NOT_EXISTS"]);
            }
            return conversation;
        }
        #endregion
    }
}
