using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IUserLevelAppService : IApplicationService
    {
        /// <summary>
        /// 创建会员等级
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        Task<Guid> CreateAsync(CreateUserLevelDto input);

        /// <summary>
        /// 更新会员等级
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateLevel(UserLevelDto input);

        /// <summary>
        /// 获得会员等级
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员等级</returns>
        Task<UserLevelDto> GetAsync(Guid id);

        /// <summary>
        /// 获得会员等级列表
        /// </summary>
        /// <param name="ids">编号</param>
        /// <returns>会员等级列表</returns>
        Task<List<UserLevelDto>> GetLevelList(List<Guid> ids);

        /// <summary>
        /// 获得会员等级列表
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        Task<List<UserLevelDto>> GetLevelList(string name, int status);

        /// <summary>
        /// 获得指定状态的会员等级列表
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns>会员等级列表</returns>
        Task<List<UserLevelDto>> GetListByStatus(int status);

        /// <summary>
        /// 修改会员的等级
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <param name="levelId">用户等级编号</param>
        /// <param name="reason">修改原因</param>
        /// <returns>无</returns>
        Task UpdateUserLevel(Guid id, Guid? levelId, string reason);
        Task AddExperience(Guid userId, int experience, UserExperienceBusinessTypes bizType, string bizId, bool isAdd = false);
    }
}
