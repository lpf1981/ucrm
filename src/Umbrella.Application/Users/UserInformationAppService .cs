using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class UserInformationAppService : ApplicationService, IUserInformationAppService
    {
        #region Fields
        private readonly IUserInformationRepository _userInformationRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public UserInformationAppService(
            IUserInformationRepository userInformationRepository)
        {
            _userInformationRepository = userInformationRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// 获取用户的下级
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>下级ID列表</returns>
        public async Task<List<Guid>> GetSubordinateId(Guid userId)
        {
            return await _userInformationRepository.GetSubordinateId(userId);
        }

        /// <summary>
        /// 根据用户ID获取用户信息
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <returns>用户信息</returns>
        public async Task<UserInformationDto> GetByUserId(Guid id)
        {
            var result = await _userInformationRepository.FirstOrDefaultAsync(c => c.UserId == id);

            return ObjectMapper.Map<UserInformation, UserInformationDto>(result);
        }

        /// <summary>
        /// 获取指定用户队列的信息
        /// </summary>
        /// <param name="userIds">用户编号</param>
        /// <returns>返回用户信息</returns>
        public async Task<List<UserInformationDto>> GetListAsync(List<Guid> userIds)
        {
            var result = await _userInformationRepository.GetListAsync(c => userIds.Contains(c.UserId));

            return ObjectMapper.Map<List<UserInformation>, List<UserInformationDto>>(result);
        }

        /// <summary>
        /// 更新用户的等级和经验
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <param name="levelId">用户等级</param>
        /// <param name="experience">用户经验</param>
        public async Task<bool> UpdateUserLevel(Guid id, Guid levelId, int experience)
        {
            var user = await _userInformationRepository.GetAsync(id);
            if (user != null)
            {
                user.Level = levelId;
                user.Experience = experience;

                await _userInformationRepository.UpdateAsync(user);
            }
            return true;
        }

        public async Task<bool> UpdateUser(Guid id, string nickname, string avatar, int sex)
        {
            var user = await _userInformationRepository.GetAsync(id);
            if (user != null)
            {
                user.Nickname = string.IsNullOrEmpty(nickname) ? user.Nickname : nickname;
                user.Avatar = string.IsNullOrEmpty(avatar) ? user.Avatar : avatar;
                user.Sex = sex > 0 ? sex : user.Sex;
                await _userInformationRepository.UpdateAsync(user);
            }
            return true;
        }

        #endregion

        #region Utility
        private async Task<UserInformation> ValidateUserExists(Guid id)
        {
            if (id == Guid.Empty)
            {
                return null;
            }
            var user = await _userInformationRepository.GetAsync(id);
            if (user == null)
            {
                throw new Exception(L["USER_NOT_EXISTS"]);
            }
            return user;
        }

        private async Task ValidateMobileUnique(Guid? userId, string mobile)
        {
            if (string.IsNullOrEmpty(mobile))
            {
                return;
            }
            var user = await _userInformationRepository.GetAsync(c => c.Mobile == mobile);
            if (user == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同 id 的用户
            if (!userId.HasValue)
            {
                throw new Exception(L["USER_MOBILE_USED"]);
            }
            if (user.Id != userId)
            {
                throw new Exception(L["USER_MOBILE_USED"]);
            }
        }

        #endregion
    }
}
