using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class UserLevelAppService : ApplicationService, IUserLevelAppService
    {
        #region Fields
        private readonly IUserLevelRepository _userLevelRepository;
        private readonly IUserLevelRecordAppService _userLevelRecordAppService;
        private readonly IUserInformationAppService _userInformationAppService;
        private readonly IUserExperienceRecordAppService _userExperienceRecordAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userLevelRepository">用户等级</param>
        public UserLevelAppService(IUserLevelRepository userLevelRepository)
        {
            _userLevelRepository = userLevelRepository;
        }

        #endregion

        #region Methods

        #region 创建会员等级

        /// <summary>
        /// 创建会员等级
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> CreateAsync(CreateUserLevelDto input)
        {
            // 校验配置是否有效
            await ValidateConfigValid(null, input.LevelName, input.Level, input.Experience);

            // 插入
            var level = ObjectMapper.Map<CreateUserLevelDto, UserLevel>(input);
            var result = await _userLevelRepository.InsertAsync(level);
            // 返回
            return result.Id;
        }
        #endregion

        #region 更新会员等级

        /// <summary>
        /// 更新会员等级
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateLevel(UserLevelDto input)
        {
            // 校验存在
            var entity = await ValidateLevelExists(input.Id);
            // 校验配置是否有效
            await ValidateConfigValid(input.Id, input.LevelName, input.Level, input.Experience);

            // 更新
            var updateObj = ObjectMapper.Map(input, entity);
            var result = await _userLevelRepository.UpdateAsync(updateObj);
            return result != null;
        }
        #endregion

        #region 获得会员等级

        /// <summary>
        /// 获得会员等级
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员等级</returns>
        public async Task<UserLevelDto> GetAsync(Guid id)
        {
            var result = await _userLevelRepository.GetAsync(id);
            return ObjectMapper.Map<UserLevel, UserLevelDto>(result);
        }
        #endregion

        #region 获得会员等级列表

        /// <summary>
        /// 获得会员等级列表
        /// </summary>
        /// <param name="ids">编号</param>
        /// <returns>会员等级列表</returns>
        public async Task<List<UserLevelDto>> GetLevelList(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<UserLevelDto>();
            }
            var result = await _userLevelRepository.GetListAsync(c => ids.Contains(c.Id));

            return ObjectMapper.Map<List<UserLevel>, List<UserLevelDto>>(result);
        }
        #endregion

        #region 获得会员等级列表

        /// <summary>
        /// 获得会员等级列表
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<List<UserLevelDto>> GetLevelList(string name, int status)
        {
            var result = await _userLevelRepository.GetListAsync(name, status);

            return ObjectMapper.Map<List<UserLevel>, List<UserLevelDto>>(result);
        }
        #endregion

        #region 获得指定状态的会员等级列表

        /// <summary>
        /// 获得指定状态的会员等级列表
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns>会员等级列表</returns>
        public async Task<List<UserLevelDto>> GetListByStatus(int status)
        {
            var result = await _userLevelRepository.GetListAsync(string.Empty, status);

            return ObjectMapper.Map<List<UserLevel>, List<UserLevelDto>>(result);
        }
        #endregion

        #region 修改会员的等级

        /// <summary>
        /// 修改会员的等级
        /// </summary>
        /// <param name="id">用户编号</param>
        /// <param name="levelId">用户等级编号</param>
        /// <param name="reason">修改原因</param>
        /// <returns>无</returns>
        public async Task UpdateUserLevel(Guid id,Guid? levelId, string reason)
        {
            var user = await _userInformationAppService.GetByUserId(id);
            if (user == null)
            {
                throw new Exception(L["USER_NOT_EXISTS"]);
            }
            // 等级未发生变化
            if (user.Level == levelId)
            {
                return;
            }

            // 1. 记录等级变动
            var levelRecord = new CreateUserLevelRecordDto();
            levelRecord.UserId = user.UserId;
            levelRecord.Remarks = reason;

            if (!levelId.HasValue)
            {
                // 取消用户等级时，需要扣减经验
                levelRecord.Experience -= user.Experience;
                levelRecord.UserExperience=0;
                levelRecord.Description="管理员取消了等级";
            }
            else
            {
                // 复制等级配置
                var userLevel = await ValidateLevelExists(levelId.Value);
                levelRecord.LevelId = userLevel.Id;
                levelRecord.Level = userLevel.Level;
                // 变动经验值 = 等级的升级经验 - 会员当前的经验；正数为增加经验，负数为扣减经验
                levelRecord.Experience = userLevel.Experience - user.Experience;
                levelRecord.UserExperience = userLevel.Experience; // 会员当前的经验 = 等级的升级经验
                levelRecord.Description = "管理员调整为：" + userLevel.LevelName;
            }
            await _userLevelRecordAppService.CreateAsync(levelRecord);

            // 2. 记录会员经验变动
            await _userExperienceRecordAppService.CreateAsync(user.Id,levelRecord.Experience, levelRecord.UserExperience,UserExperienceBusinessTypes.ADMIN,UserExperienceBusinessTypes.ADMIN.ToString());

            // 3. 更新会员表上的等级编号、经验值
            await _userInformationAppService.UpdateUserLevel(user.Id, levelId.Value,levelRecord.UserExperience);

            // 4. 给会员发送等级变动消息
        }
        #endregion

        #region 增加会员经验

        public async Task AddExperience(Guid userId, int experience, UserExperienceBusinessTypes bizType, string bizId,bool isAdd=false)
        {
            if (experience == 0)
            {
                return;
            }
            if (!isAdd && experience > 0)
            {
                experience = -experience;
            }

            // 1. 创建经验记录
            var user =await _userInformationAppService.GetByUserId(userId);
            int userExperience =user.Experience;
            userExperience = Math.Max(userExperience + experience, 0);  // 防止扣出负数
            var levelRecord = new CreateUserLevelRecordDto { UserId = user.Id ,Experience = experience, UserExperience = userExperience, LevelId = user.Level.Value };
            await _userExperienceRecordAppService.CreateAsync(userId, experience, userExperience,bizType, bizId);

            // 2.1 保存等级变更记录
            var newLevel =await CalculateNewLevel(user, userExperience);
            if (newLevel != null)
            {
                ObjectMapper.Map(newLevel, levelRecord);
                await _userLevelRecordAppService.CreateAsync(levelRecord);

                // 2.2 给会员发送等级变动消息
                NotifyMemberLevelChange(userId, newLevel);
            }

            // 3. 更新会员表上的等级编号、经验值
            await _userInformationAppService.UpdateUserLevel(user.Id, levelRecord.LevelId, userExperience);
        }
        #endregion

        #endregion

        #region Utility

        private async Task<UserLevel> ValidateLevelExists(Guid id)
        {
            var level = await _userLevelRepository.GetAsync(id);
            if (level == null)
            {
                throw new Exception(L["LEVEL_NOT_EXISTS"]);
            }
            return level;
        }

        private async Task ValidateConfigValid(Guid? id, string name, int level, int experience)
        {
            var list = await _userLevelRepository.GetListAsync();
            // 校验名称唯一
            ValidateNameUnique(list, id, name);
            // 校验等级唯一
            ValidateLevelUnique(list, id, level);
            // 校验升级所需经验是否有效: 大于前一个等级，小于下一个级别
            ValidateExperienceOutRange(list, id, level, experience);
        }

        private void ValidateNameUnique(List<UserLevel> list, Guid? id, string name)
        {
            foreach (var level in list)
            {
                if (level.LevelName != name)
                {
                    continue;
                }
                if (!id.HasValue || id != level.Id)
                {
                    throw new Exception(L["LEVEL_NAME_EXISTS"]);
                }
            }
        }

        private void ValidateLevelUnique(List<UserLevel> list, Guid? id, int level)
        {
            foreach (var _level in list)
            {
                if (_level.Level != level)
                {
                    continue;
                }

                if (!id.HasValue || id != _level.Id)
                {
                    throw new Exception(L["LEVEL_VALUE_EXISTS"]);
                }
            }
        }

        private void ValidateExperienceOutRange(List<UserLevel> list, Guid? id, int level, int experience)
        {
            foreach (var _level in list)
            {
                if (_level.Id == id)
                {
                    continue;
                }

                if (_level.Level < level)
                {
                    // 经验大于前一个等级
                    if (experience <= _level.Experience)
                    {
                        throw new Exception(L["LEVEL_EXPERIENCE_MIN"]);
                    }
                }
                else if (_level.Level > level)
                {
                    //小于下一个级别
                    if (experience >= _level.Experience)
                    {
                        throw new Exception(L["LEVEL_EXPERIENCE_MAX"]);
                    }
                }
            }
        }

        /// <summary>
        /// 计算会员等级
        /// </summary>
        /// <param name="user">会员</param>
        /// <param name="userExperience">会员当前的经验值</param>
        /// <returns>会员新的等级，null表示无变化</returns>
        private async Task<UserLevelDto> CalculateNewLevel(UserInformationDto user, int userExperience)
        {
            List<UserLevelDto> list = await GetEnableLevelList();
            if (list == null|| list.Count ==0)
            {
                return null;
            }

            var matchLevel = list.Where(level => userExperience >= level.Experience).OrderByDescending(level => level.Level).ThenBy(level => level == null).FirstOrDefault();  
            if (matchLevel == null)
            {
                return null;
            }

            // 等级没有变化
            if (matchLevel.Id ==user.Level)
            {
                return null;
            }

            return matchLevel;
        }

        /// <summary>
        /// 获得开启状态的会员等级列表
        /// </summary>
        /// <returns>会员等级列表</returns>
        private async Task<List<UserLevelDto>> GetEnableLevelList()
        {
            return await GetListByStatus(0);
        }

        /// <summary>
        /// 给会员发消息
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="level"></param>
        private void NotifyMemberLevelChange(Guid userId, UserLevelDto level)
        {
            //todo: 给会员发消息
        }
        #endregion
    }
}
