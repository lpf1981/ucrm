using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Users;

namespace Umbrella.Users
{
    public interface IUserInformationAppService : IApplicationService
    {
        Task<List<Guid>> GetSubordinateId(Guid userId);

        /// <summary>
        /// 根据用户ID获取用户信息
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <returns>用户信息</returns>
        Task<UserInformationDto> GetByUserId(Guid id);

        /// <summary>
        /// 获取指定用户队列的信息
        /// </summary>
        /// <param name="userIds">用户编号</param>
        /// <returns>返回用户信息</returns>
        Task<List<UserInformationDto>> GetListAsync(List<Guid> userIds);

        /// <summary>
        /// 更新用户的等级和经验
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <param name="levelId">用户等级</param>
        /// <param name="experience">用户经验</param>
        Task<bool> UpdateUserLevel(Guid id, Guid levelId, int experience);

        Task<bool> UpdateUser(Guid id, string nickname, string avatar, int sex);
    }
}
